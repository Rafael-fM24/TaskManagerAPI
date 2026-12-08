using Application.DTOs.TaskNote;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Exceptions;

namespace Application.Services;

public class TaskNoteService : ITaskNoteService
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly ICurrentUserService _currentUserService;

    private Guid UserId => _currentUserService.UserId;

    public TaskNoteService(ITaskItemRepository taskItemRepository, ICurrentUserService currentUserService)
    {
        _taskItemRepository = taskItemRepository;
        _currentUserService = currentUserService;
    }

    public async Task CreateAsync(
        Guid taskItemId, 
        CreateTaskNoteDTO dto, 
        CancellationToken cancellationToken)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskItemId, UserId, cancellationToken);

        if (task == null)
            throw new NotFoundException("Task not found.");

        task.AddNote(dto.Note);
        task.InProgress();

        await _taskItemRepository.SaveAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Guid taskItemId,
        int noteId,
        UpdateTaskNoteDTO dto,
        CancellationToken cancellationToken)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskItemId, UserId, cancellationToken);

        if (task == null)
            throw new NotFoundException("Task not found.");

        task.UpdateNote(noteId, dto.Note);

        await _taskItemRepository.SaveAsync(cancellationToken);
    }
    
    public async Task DeleteAsync(
        Guid taskItemId,
        int noteId,
        CancellationToken cancellationToken)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskItemId, UserId, cancellationToken);

        if (task == null)
            throw new NotFoundException("Task not found.");

        task.RemoveNote(noteId);

        await _taskItemRepository.SaveAsync(cancellationToken);
    }

    public async Task MarkAsDoneAsync(
        Guid taskItemId, 
        int noteId,
        CancellationToken cancellationToken)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskItemId, UserId, cancellationToken);

        if (task == null)
            throw new NotFoundException("Task not found.");

        task.MarkNoteAsDone(noteId);
        
        if(task.AllNotesDone(noteId))
            task.Complete();
        else
            task.InProgress();

        await _taskItemRepository.SaveAsync(cancellationToken);
    }

    public async Task MarkAsUndoneAsync(
        Guid taskItemId, 
        int noteId,
        CancellationToken cancellationToken)
    {
        var task = await _taskItemRepository.GetByIdAsync(taskItemId, UserId, cancellationToken);

        if (task == null)
            throw new NotFoundException("Task not found.");

        task.MarkNoteAsUndone(noteId);
        
        task.InProgress();

        await _taskItemRepository.SaveAsync(cancellationToken);
    }
}