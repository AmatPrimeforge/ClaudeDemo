using ClaudeDemo.Common;
using ClaudeDemo.Features.Menu;

namespace ClaudeDemo.Features.Orders;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid MenuItemId { get; private set; }
    public string MenuItemName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Subtotal { get; private set; }

    public Order? Order { get; private set; }
    public MenuItem? MenuItem { get; private set; }

    private OrderItem() { }

    internal static OrderItem Create(Guid orderId, MenuItem item, int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be positive");

        return new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            MenuItemId = item.Id,
            MenuItemName = item.Name,
            Quantity = quantity,
            UnitPrice = item.Price,
            Subtotal = item.Price * quantity
        };
    }

    internal void UpdateQuantity(int newQuantity)
    {
        if (newQuantity <= 0)
            throw new DomainException("Quantity must be positive");

        Quantity = newQuantity;
        Subtotal = UnitPrice * newQuantity;
    }
}
