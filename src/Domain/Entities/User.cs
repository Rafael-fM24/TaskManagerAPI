using Domain.Exceptions;

namespace Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    
    public string Username { get; private set; } = string.Empty;
    
    public string Email { get; private set; } = string.Empty;
    
    public string PasswordHash { get; private set; } = string.Empty;
    
    public ICollection<TaskItem> Tasks { get; private set; } = new List<TaskItem>();
    
    private User() { }

    public User(string username, string email, string passwordHash)
    {
        ValidateUsername(username);
        ValidateEmail(email);
        ValidatePasswordHash(passwordHash);
        
        Id = Guid.NewGuid();
        Username = username.Trim();
        Email = email.Trim();
        PasswordHash = passwordHash;
    }

    public void Update(string username, string email)
    {
        ValidateUsername(username);
        ValidateEmail(email);

        Username = username.Trim();
        Email = email.Trim();
    }
    
    public void ChangePassword(string passwordHash)
    {
        ValidatePasswordHash(passwordHash);

        PasswordHash = passwordHash;
    }
    
    private static void ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("Username is required.");

        if (username.Length > 50)
            throw new DomainException("Username cannot exceed 50 characters.");
    }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email is required.");

        if (email.Length > 254)
            throw new DomainException("Email cannot exceed 254 characters.");
    }

    private static void ValidatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash is required.");
    }
}