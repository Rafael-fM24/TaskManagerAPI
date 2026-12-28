using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    
    Task<bool> EmailExistsAsync(
        string email,
        Guid? excludedUserId = null,
        CancellationToken cancellationToken = default);
    
    void Add(User user);
    
    void RemoveUser(User user);

    Task SaveAsync(CancellationToken cancellationToken);
}