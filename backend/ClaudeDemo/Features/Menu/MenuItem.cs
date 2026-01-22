using ClaudeDemo.Common;

namespace ClaudeDemo.Features.Menu;

public class MenuItem
{
    public Guid Id { get; private set; }
    public Guid CategoryId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string? ImageUrl { get; private set; }
    public bool IsAvailable { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Category? Category { get; private set; }

    private MenuItem() { }

    public static MenuItem Create(string name, string description, decimal price, Guid categoryId, string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Menu item name is required");
        if (price < 0)
            throw new DomainException("Price cannot be negative");

        return new MenuItem
        {
            Id = Guid.NewGuid(),
            CategoryId = categoryId,
            Name = name,
            Description = description ?? string.Empty,
            Price = price,
            ImageUrl = imageUrl,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string name, string description, decimal price, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Menu item name is required");
        if (price < 0)
            throw new DomainException("Price cannot be negative");

        Name = name;
        Description = description ?? string.Empty;
        Price = price;
        ImageUrl = imageUrl;
    }

    public void MarkAvailable() => IsAvailable = true;
    public void MarkUnavailable() => IsAvailable = false;
}
