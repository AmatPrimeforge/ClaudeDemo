using ClaudeDemo.Common;
using ClaudeDemo.Features.Auth;
using ClaudeDemo.Features.Menu;

namespace ClaudeDemo.Features.Orders;

public class Order
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? PaymentIntentId { get; private set; }
    public PaymentStatus PaymentStatus { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? PickupTime { get; private set; }
    public string? Notes { get; private set; }

    public User? User { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public static Order Create(Guid userId, IEnumerable<(MenuItem item, int quantity)> items, DateTime? pickupTime = null, string? notes = null)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            PickupTime = pickupTime,
            Notes = notes
        };

        foreach (var (item, qty) in items)
            order.AddItem(item, qty);

        if (order._items.Count == 0)
            throw new DomainException("Order must have at least one item");

        return order;
    }

    public void AddItem(MenuItem item, int quantity)
    {
        if (!item.IsAvailable)
            throw new DomainException($"Item '{item.Name}' is not available");
        if (quantity <= 0)
            throw new DomainException("Quantity must be positive");

        var existingItem = _items.FirstOrDefault(i => i.MenuItemId == item.Id);
        if (existingItem != null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + quantity);
        }
        else
        {
            _items.Add(OrderItem.Create(Id, item, quantity));
        }

        RecalculateTotal();
    }

    public void MarkPaid(string paymentIntentId)
    {
        if (PaymentStatus != PaymentStatus.Pending)
            throw new DomainException("Order payment already processed");

        PaymentStatus = PaymentStatus.Succeeded;
        PaymentIntentId = paymentIntentId;
        Status = OrderStatus.Confirmed;
    }

    public void MarkPaymentFailed()
    {
        if (PaymentStatus != PaymentStatus.Pending)
            throw new DomainException("Order payment already processed");

        PaymentStatus = PaymentStatus.Failed;
        Status = OrderStatus.Cancelled;
    }

    public void Approve()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException("Can only approve confirmed orders");

        Status = OrderStatus.Preparing;
    }

    public void Reject(string reason)
    {
        if (Status == OrderStatus.Completed)
            throw new DomainException("Cannot reject completed orders");

        Status = OrderStatus.Cancelled;
        // If paid, should trigger refund
    }

    public void MarkReady()
    {
        if (Status != OrderStatus.Preparing)
            throw new DomainException("Can only mark preparing orders as ready");

        Status = OrderStatus.Ready;
    }

    public void Complete()
    {
        if (Status != OrderStatus.Ready)
            throw new DomainException("Can only complete ready orders");

        Status = OrderStatus.Completed;
    }

    public void MarkRefunded()
    {
        if (PaymentStatus != PaymentStatus.Succeeded)
            throw new DomainException("Can only refund paid orders");

        PaymentStatus = PaymentStatus.Refunded;
        Status = OrderStatus.Cancelled;
    }

    private void RecalculateTotal() => TotalAmount = _items.Sum(i => i.Subtotal);
}
