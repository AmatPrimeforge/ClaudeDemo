using ClaudeDemo.Common;

namespace ClaudeDemo.Features.Auth;

public enum UserRole
{
    Customer,
    Admin
}

public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User() { }

    public static User Create(string email, string password, string fullName, string phone, UserRole role = UserRole.Customer)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            throw new DomainException("Password must be at least 6 characters");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required");

        return new User
        {
            Id = Guid.NewGuid(),
            Email = email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            FullName = fullName,
            Phone = phone ?? string.Empty,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static User CreateWithHashedPassword(string email, string passwordHash, string fullName, string phone, UserRole role)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash,
            FullName = fullName,
            Phone = phone ?? string.Empty,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool VerifyPassword(string password)
    {
        return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
    }

    public void UpdateProfile(string fullName, string phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Full name is required");

        FullName = fullName;
        Phone = phone ?? string.Empty;
    }
}
