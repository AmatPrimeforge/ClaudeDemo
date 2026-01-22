using FluentAssertions;
using ClaudeDemo.Common;
using ClaudeDemo.Features.Menu;
using ClaudeDemo.Features.Orders;

namespace ClaudeDemo.Tests.Features.Orders;

public class OrderTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _categoryId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidItems_CalculatesTotalCorrectly()
    {
        // Arrange
        var item1 = MenuItem.Create("Jollof Rice", "Delicious rice", 2500m, _categoryId);
        var item2 = MenuItem.Create("Suya", "Spicy beef", 1500m, _categoryId);

        // Act
        var order = Order.Create(_userId, new[] { (item1, 2), (item2, 1) });

        // Assert
        order.TotalAmount.Should().Be(6500m); // 2500*2 + 1500*1
        order.Items.Should().HaveCount(2);
        order.Status.Should().Be(OrderStatus.Pending);
        order.PaymentStatus.Should().Be(PaymentStatus.Pending);
    }

    [Fact]
    public void Create_WithNoItems_ThrowsDomainException()
    {
        // Act
        var act = () => Order.Create(_userId, Array.Empty<(MenuItem, int)>());

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*at least one item*");
    }

    [Fact]
    public void AddItem_WhenUnavailable_ThrowsDomainException()
    {
        // Arrange
        var item1 = MenuItem.Create("Available Item", "Test", 100m, _categoryId);
        var item2 = MenuItem.Create("Sold Out Item", "Test", 100m, _categoryId);
        item2.MarkUnavailable();

        var order = Order.Create(_userId, new[] { (item1, 1) });

        // Act
        var act = () => order.AddItem(item2, 1);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*not available*");
    }

    [Fact]
    public void AddItem_WithZeroQuantity_ThrowsDomainException()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) });
        var anotherItem = MenuItem.Create("Another Item", "Test", 50m, _categoryId);

        // Act
        var act = () => order.AddItem(anotherItem, 0);

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*positive*");
    }

    [Fact]
    public void MarkPaid_WhenPending_TransitionsToConfirmed()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) });

        // Act
        order.MarkPaid("pi_123");

        // Assert
        order.PaymentStatus.Should().Be(PaymentStatus.Succeeded);
        order.Status.Should().Be(OrderStatus.Confirmed);
        order.PaymentIntentId.Should().Be("pi_123");
    }

    [Fact]
    public void MarkPaid_WhenAlreadyPaid_ThrowsDomainException()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) });
        order.MarkPaid("pi_123");

        // Act
        var act = () => order.MarkPaid("pi_456");

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*already processed*");
    }

    [Fact]
    public void Approve_WhenConfirmed_TransitionsToPreparing()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) });
        order.MarkPaid("pi_123");

        // Act
        order.Approve();

        // Assert
        order.Status.Should().Be(OrderStatus.Preparing);
    }

    [Fact]
    public void Approve_WhenNotConfirmed_ThrowsDomainException()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) }); // Status = Pending

        // Act
        var act = () => order.Approve();

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*confirmed*");
    }

    [Fact]
    public void MarkReady_WhenPreparing_TransitionsToReady()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) });
        order.MarkPaid("pi_123");
        order.Approve();

        // Act
        order.MarkReady();

        // Assert
        order.Status.Should().Be(OrderStatus.Ready);
    }

    [Fact]
    public void Complete_WhenReady_TransitionsToCompleted()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) });
        order.MarkPaid("pi_123");
        order.Approve();
        order.MarkReady();

        // Act
        order.Complete();

        // Assert
        order.Status.Should().Be(OrderStatus.Completed);
    }

    [Fact]
    public void Reject_WhenCompleted_ThrowsDomainException()
    {
        // Arrange
        var item = MenuItem.Create("Test Item", "Test", 100m, _categoryId);
        var order = Order.Create(_userId, new[] { (item, 1) });
        order.MarkPaid("pi_123");
        order.Approve();
        order.MarkReady();
        order.Complete();

        // Act
        var act = () => order.Reject("test reason");

        // Assert
        act.Should().Throw<DomainException>()
            .WithMessage("*completed*");
    }
}
