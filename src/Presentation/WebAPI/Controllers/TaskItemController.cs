using Application.DTOs.TaskItem;
using Application.DTOs.TaskNote;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiVersion(1.0)]
[Authorize]
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class TaskItemController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;
    private readonly ITaskNoteService _taskNoteService;

    public TaskItemController(ITaskItemService taskItemService, ITaskNoteService taskNoteService)
    {
        _taskItemService = taskItemService ?? throw new ArgumentNullException(nameof(taskItemService));
        _taskNoteService = taskNoteService ?? throw new ArgumentNullException(nameof(taskNoteService));
    }
    
    [HttpGet]
    public async Task<IActionResult> GetMyTasks(
        int pageNumber, 
        int pageQuantity,
        CancellationToken cancellationToken)
    {
        var tasks = await _taskItemService.GetAllTasksAsync(
            pageNumber, 
            pageQuantity, 
            cancellationToken);
        
        return Ok(tasks);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateTaskItemDTO dto, CancellationToken cancellationToken)
    {
        await _taskItemService.CreateAsync(dto, cancellationToken);

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(
        Guid id, 
        UpdateTaskItemDTO dto, 
        CancellationToken cancellationToken)
    {
        await _taskItemService.UpdateAsync(id, dto, cancellationToken);

        return NoContent();
    }
    
    [HttpPatch("{id:guid}/in-progress")]
    public async Task<IActionResult> InProgress(Guid id, CancellationToken cancellationToken)
    {
        await _taskItemService.InProgressAsync(id, cancellationToken);

        return NoContent();
    }
    
    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken)
    {
        await _taskItemService.CompletedAsync(id, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _taskItemService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
    
    [HttpGet("{taskItemId:guid}/notes")]
    public async Task<IActionResult> GetNotes(
        Guid taskItemId, 
        int pageNumber, 
        int pageQuantity,
        CancellationToken cancellationToken)
    {
        var notes = await _taskItemService.GetNotesAsync(
            taskItemId,
            pageNumber,
            pageQuantity,
            cancellationToken);

        return Ok(notes);
    }

    [HttpPost("{taskItemId:guid}/notes")]
    public async Task<IActionResult> CreateNote(
        Guid taskItemId, 
        CreateTaskNoteDTO dto, 
        CancellationToken cancellationToken)
    {
        await _taskNoteService.CreateAsync(taskItemId, dto, cancellationToken);
        
        return StatusCode(StatusCodes.Status201Created);
    }
    
    [HttpPut("{taskItemId:guid}/notes/{id:int}")]
     public async Task<IActionResult> UpdateNote(
         Guid taskItemId, 
         int id, 
         UpdateTaskNoteDTO dto,
         CancellationToken cancellationToken)
     {
         await _taskNoteService.UpdateAsync(
             taskItemId, 
             id, 
             dto,
             cancellationToken);

         return NoContent();
     }
     
    [HttpPatch("{taskItemId:guid}/notes/{id:int}/mark-as-done")]
     public async Task<IActionResult> MarkAsDone(
         Guid taskItemId, 
         int id,
         CancellationToken cancellationToken)
     {
         await _taskNoteService.MarkAsDoneAsync(
             taskItemId, 
             id,
             cancellationToken);
         
         return NoContent();
     }
     
     [HttpPatch("{taskItemId:guid}/notes/{id:int}/mark-as-undone")]
     public async Task<IActionResult> MarkAsUndone(
         Guid taskItemId, 
         int id,
         CancellationToken cancellationToken)
     {
         await _taskNoteService.MarkAsUndoneAsync(
             taskItemId, 
             id,
             cancellationToken);
         
         return NoContent();
     }
     
     [HttpDelete("{taskItemId:guid}/notes/{id:int}")]
     public async Task<IActionResult> DeleteNote(
         Guid taskItemId, 
         int id,
         CancellationToken cancellationToken)
     {
         await _taskNoteService.DeleteAsync(
             taskItemId, 
             id,
             cancellationToken);
         
         return NoContent();
     }
}