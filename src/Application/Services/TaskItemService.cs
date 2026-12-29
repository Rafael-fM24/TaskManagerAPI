using System.ComponentModel.DataAnnotations;
using Application.DTOs.TaskItem;
using Application.DTOs.TaskNote;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    
    private Guid UserId => _currentUserService.UserId;
    
    private async Task<TaskItem> GetTaskItemAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemRepository.GetByIdAsync(
            id,
            UserId,
            cancellationToken);

        if (taskItem == null)
            throw new NotFoundException("TaskItem not found");

        return taskItem;
    }

    public TaskItemService(ITaskItemRepository taskItemRepository,
        IMapper mapper, 
        ICurrentUserService currentUserService)
    {
        _taskItemRepository = taskItemRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<TaskItemDTO>> GetAllTasksAsync(
        int pageNumber, 
        int pageQuantity,
        CancellationToken cancellationToken)
    {
        if (pageNumber < 0)
            throw new ValidationException("Page number cannot be negative.");

        if (pageQuantity <= 0 || pageQuantity > 100)
            throw new ValidationException("Page quantity must be between 1 and 100.");
        
        var taskItems = await _taskItemRepository.GetByUserIdAsync(
            UserId, 
            pageNumber, 
            pageQuantity,
            cancellationToken);

        return _mapper.Map<IReadOnlyList<TaskItemDTO>>(taskItems);
    }

    public async Task<IReadOnlyList<TaskNoteDTO>> GetNotesAsync(
        Guid taskItemId, 
        int pageNumber, 
        int pageQuantity,
        CancellationToken cancellationToken)
    {
        if (pageNumber < 0)
            throw new ValidationException("Page number cannot be negative.");

        if (pageQuantity <= 0 || pageQuantity > 100)
            throw new ValidationException("Page quantity must be between 1 and 100.");
        
        var notes = await _taskItemRepository.GetNotesAsync(
            taskItemId,
            UserId,
            pageNumber,
            pageQuantity,
            cancellationToken);

        return _mapper.Map<IReadOnlyList<TaskNoteDTO>>(notes);
    }

    public async Task CreateAsync(CreateTaskItemDTO dto, CancellationToken cancellationToken)
    {
        var taskItem = new TaskItem(
            UserId,
            dto.Title,
            dto.Description,
            dto.DueDate,
            dto.Priority);
        
        _taskItemRepository.Add(taskItem);
        await _taskItemRepository.SaveAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Guid id, 
        UpdateTaskItemDTO dto, 
        CancellationToken cancellationToken)
    {
        var taskItem = await GetTaskItemAsync(id, cancellationToken);
        
        taskItem.Update(
            dto.Title,
            dto.Description,
            dto.DueDate,
            dto.Priority);
        
        await _taskItemRepository.SaveAsync(cancellationToken);
    }
    
    public async Task InProgressAsync(Guid id, CancellationToken cancellationToken)
    {
        var taskItem = await GetTaskItemAsync(id, cancellationToken);
        
        taskItem.InProgress();
        
        await _taskItemRepository.SaveAsync(cancellationToken);
    }

    public async Task CompletedAsync(Guid id, CancellationToken cancellationToken)
    {
        var taskItem = await GetTaskItemAsync(id, cancellationToken);
        
        taskItem.Complete();
        
        await _taskItemRepository.SaveAsync(cancellationToken);
    }
    
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var taskItem = await GetTaskItemAsync(id, cancellationToken);
        
        _taskItemRepository.Remove(taskItem);
        await _taskItemRepository.SaveAsync(cancellationToken);
    }
}