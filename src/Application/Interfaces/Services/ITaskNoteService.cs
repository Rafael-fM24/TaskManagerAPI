using Application.DTOs.TaskNote;

namespace Application.Interfaces.Services;

public interface ITaskNoteService
{
    Task CreateAsync(
        Guid taskItemId, 
        CreateTaskNoteDTO dto,
        CancellationToken cancellationToken);
    
    Task UpdateAsync(
        Guid taskItemId, 
        int id, 
        UpdateTaskNoteDTO dto, 
        CancellationToken cancellationToken);
    
    Task DeleteAsync(
        Guid taskItemId, 
        int id,
        CancellationToken cancellationToken);
    
    Task MarkAsDoneAsync(
        Guid taskItemId,
        int noteId, 
        CancellationToken cancellationToken);

    Task MarkAsUndoneAsync(
        Guid taskItemId,
        int noteId, 
        CancellationToken cancellationToken);
}