using Application.DTOs.TaskItem;
using Application.DTOs.TaskNote;

namespace Application.Interfaces.Services;

public interface ITaskItemService
{
    Task <IReadOnlyList<TaskItemDTO>> GetAllTasksAsync(
        int pageNumber, 
        int pageQuantity,
        CancellationToken cancellationToken);
    
    Task<IReadOnlyList<TaskNoteDTO>> GetNotesAsync(
        Guid taskItemId,
        int pageNumber,
        int pageQuantity,
        CancellationToken cancellationToken);
    
    Task CreateAsync(CreateTaskItemDTO dto, CancellationToken cancellationToken);
    
    Task UpdateAsync(
        Guid id, 
        UpdateTaskItemDTO dto, 
        CancellationToken cancellationToken);
    
    Task InProgressAsync(Guid id, CancellationToken cancellationToken);
    
    Task CompletedAsync(Guid id, CancellationToken cancellationToken);
    
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}