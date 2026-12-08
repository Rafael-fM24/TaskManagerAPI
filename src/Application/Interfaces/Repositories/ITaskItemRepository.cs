using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface ITaskItemRepository
{
    Task<TaskItem?> GetByIdAsync(
        Guid id, 
        Guid userId,
        CancellationToken cancellationToken);
    
    Task<IReadOnlyList<TaskItem>> GetByUserIdAsync(
        Guid userId, 
        int pageNumber, 
        int pageQuantity,
        CancellationToken cancellationToken);
    
    Task<IReadOnlyList<TaskNote>> GetNotesAsync(
        Guid taskItemId,
        Guid userId,
        int pageNumber,
        int pageQuantity,
        CancellationToken cancellationToken);
    
    void Add(TaskItem taskItem);
    
    void Remove(TaskItem taskItem);
    
    Task SaveAsync(CancellationToken cancellationToken);
}