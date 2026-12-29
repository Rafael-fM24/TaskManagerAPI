using System.ComponentModel.DataAnnotations;
using Application.DTOs.TaskItem;
using Application.DTOs.TaskNote;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Moq;

namespace Application.UnitTest.Services;

public class TaskItemServiceTests
{
    private readonly Mock<ITaskItemRepository> _taskItemRepositoryMock = new ();
    private readonly Mock<IMapper> _mapperMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly List<TaskItem> _taskItems;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;
    
    public TaskItemServiceTests()
    {
        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_userId);
        
        _taskItems =
        [
            new TaskItem(
                _userId,
                "Title1",
                "Description1",
                new DateTime(2026, 9, 10),
                PriorityLevel.Low),

            new TaskItem(
                _userId,
                "Title2",
                "Description2",
                null,
                PriorityLevel.High)
        ];
    }
    
    private TaskItemService CreateService()
    {
        return new TaskItemService(
            _taskItemRepositoryMock.Object,
            _mapperMock.Object,
            _currentUserServiceMock.Object);
    }

    #region GetAllTasks
    [Fact]
    public async Task GetAllTasksAsync_ShouldReturnUserTasks()
    {
        // Arrange
        var taskItemsDTO = new List<TaskItemDTO>
        {
            new(),
            new()
        };

        _taskItemRepositoryMock
            .Setup(x => x.GetByUserIdAsync(_userId, 0, 5, _cancellationToken))
            .ReturnsAsync(_taskItems);

        _mapperMock
            .Setup(x => x.Map<IReadOnlyList<TaskItemDTO>>(_taskItems))
            .Returns(taskItemsDTO);
        
        var service = CreateService();
        
        // Act
        var result = await service.GetAllTasksAsync(0, 5, _cancellationToken);

        // Assert
        _taskItemRepositoryMock.Verify(
            x => x.GetByUserIdAsync(_userId, 0, 5, _cancellationToken),
            Times.Once);
        
        Assert.NotNull(result);
        Assert.Equal(taskItemsDTO, result);
        
        _mapperMock.Verify(
            x => x.Map<IReadOnlyList<TaskItemDTO>>(_taskItems), 
            Times.Once);
    }
    
    [Fact]
    public async Task GetAllTasksAsync_ShouldThrowValidationException_WhenPageNumberIsNegative()
    {
        // Arrange
        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => service.GetAllTasksAsync(-1, 5, _cancellationToken));

        _taskItemRepositoryMock.Verify(
            x => x.GetByUserIdAsync(
                _userId,
                -1,
                5,
                _cancellationToken),
            Times.Never);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    public async Task GetAllTasksAsync_ShouldThrowValidationException_WhenPageQuantityIsInvalid(int pageQuantity)
    {
        // Arrange
        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => service.GetAllTasksAsync(0, pageQuantity, _cancellationToken));

        _taskItemRepositoryMock.Verify(
            x => x.GetByUserIdAsync(
                _userId,
                0,
                pageQuantity,
                _cancellationToken),
            Times.Never);
    }
    #endregion

    #region GetNotes
    [Fact]
    public async Task GetNotesAsync_ShouldReturnNotes()
    {
        // Arrange
        _taskItems[1].AddNote("Note1");
        _taskItems[1].AddNote("Note2");
        
        var notes = _taskItems[1].Notes.ToList();

        var notesDTO = new List<TaskNoteDTO>
        {
            new(),
            new()
        };
        
        _taskItemRepositoryMock
            .Setup(x => x.GetNotesAsync(
                _taskItems[1].Id, 
                _userId, 
                0, 
                5,
                _cancellationToken))
            .ReturnsAsync(notes);
        
        _mapperMock
            .Setup(x => x.Map<IReadOnlyList<TaskNoteDTO>>(notes))
            .Returns(notesDTO);
        
        var service = CreateService();
        
        // Act
        var result = await service.GetNotesAsync(
            _taskItems[1].Id,  
            0, 
            5, 
            _cancellationToken);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(notesDTO, result);
        
        _taskItemRepositoryMock.Verify(
            x => x.GetNotesAsync(
                _taskItems[1].Id,
                _userId,
                0,
                5,
                _cancellationToken),
            Times.Once);

        _mapperMock.Verify(
            x => x.Map<IReadOnlyList<TaskNoteDTO>>(notes),
            Times.Once);
    }
    
    [Theory]
    [InlineData(-1, 5)]
    [InlineData(0, 0)]
    [InlineData(0, 101)]
    public async Task GetNotesAsync_ShouldThrowValidationException_WhenPaginationIsInvalid(
        int pageNumber,
        int pageQuantity)
    {
        // Arrange
        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => service.GetNotesAsync(
                _taskItems[0].Id,
                pageNumber,
                pageQuantity,
                _cancellationToken));

        _taskItemRepositoryMock.Verify(
            x => x.GetNotesAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                _cancellationToken),
            Times.Never);
    }
    #endregion
    
    #region Create
    [Fact]
    public async Task CreateAsync_ShouldCreateTask()
    {
        // Arrange
        var dto = new CreateTaskItemDTO()
        {
            Title = "New Title",
            Description = "New Description",
            DueDate = null,
            Priority = PriorityLevel.None,
        };
        
        var service = CreateService();
        
        // Act
        await service.CreateAsync(dto, _cancellationToken);
        
        // Assert
        _taskItemRepositoryMock.Verify(
            x => x.Add(It.Is<TaskItem>(task =>
                task.UserId == _userId &&
                task.Title == dto.Title &&
                task.Description == dto.Description &&
                task.DueDate == dto.DueDate &&
                task.Priority == dto.Priority
            )),
            Times.Once);
        
        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
    }
    #endregion

    #region Update
    [Fact]
    public async Task UpdateAsync_ShouldUpdateTask()
    {
        // Arrange
        var dto = new UpdateTaskItemDTO
        {
            Title = "Title",
            Description = _taskItems[0].Description,
            DueDate = _taskItems[0].DueDate,
            Priority = _taskItems[0].Priority
        };
        
        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                _taskItems[0].Id, 
                _userId,
                _cancellationToken))
            .ReturnsAsync(_taskItems[0]);

        var service = CreateService();

        // Act
        await service.UpdateAsync(
            _taskItems[0].Id, 
            dto,
            _cancellationToken);
       
        // Assert
        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
       
        Assert.Equal(dto.Title, _taskItems[0].Title);
        Assert.Equal(dto.Description, _taskItems[0].Description);
        Assert.Equal(dto.DueDate, _taskItems[0].DueDate);
        Assert.Equal(dto.Priority, _taskItems[0].Priority);
    }
    
    [Fact]
    public async Task UpdateAsync_WhenTaskNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var taskItemId = Guid.NewGuid();

        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId, 
                _userId,
                _cancellationToken))
            .ReturnsAsync((TaskItem?)null);

        var service = CreateService();

        // Act and Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.UpdateAsync(taskItemId, new UpdateTaskItemDTO
            {
                Title = "Title",
                Description = "Description",
                DueDate = null,
                Priority = PriorityLevel.Low,
            },
            _cancellationToken));
        
        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }
    
    [Theory]
    [InlineData(PriorityLevel.None)]
    [InlineData(PriorityLevel.Low)]
    [InlineData(PriorityLevel.Medium)]
    [InlineData(PriorityLevel.High)]
    public async Task UpdateAsync_ShouldUpdatePriority(PriorityLevel priority)
    {
        // Arrange
        var dto = new UpdateTaskItemDTO
        {
            Title = _taskItems[1].Title,
            Description = _taskItems[1].Description,
            DueDate = _taskItems[1].DueDate,
            Priority = priority
        };
        
        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                _taskItems[1].Id, 
                _userId,
                _cancellationToken))
            .ReturnsAsync(_taskItems[1]);

        var service = CreateService();
        
        // Act 
        await service.UpdateAsync(
            _taskItems[1].Id, 
            dto,
            _cancellationToken);
        
        // Assert
        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
        
        Assert.Equal(dto.Priority, _taskItems[1].Priority);
    }
    #endregion

    #region InProgress
    [Fact]
    public async Task InProgressAsync_ShouldSetTaskAsInProgressAndSave()
    {
        // Arrange
        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                _taskItems[0].Id, 
                _userId,
                _cancellationToken))
            .ReturnsAsync(_taskItems[0]);
        
        var service = CreateService();

        // Act
        await service.InProgressAsync(
            _taskItems[0].Id,
            _cancellationToken);
        
        // Assert
        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken), 
            Times.Once);
        
        Assert.Equal(Status.InProgress, _taskItems[0].Status);
    }

    [Fact]
    public async Task InProgressAsync_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        var taskItemId = Guid.NewGuid();
        
        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId, 
                _userId,
                _cancellationToken))
            .ReturnsAsync((TaskItem?)null);
        
        var service = CreateService();
        
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.InProgressAsync(taskItemId, _cancellationToken));
        
        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken), 
            Times.Never);
    }
    #endregion

    #region Completed
    [Fact]
    public async Task CompletedAsync_ShouldSetTaskCompleteAndSave()
    {
        // Arrange
        _taskItems[1].InProgress();

        Assert.Equal(Status.InProgress, _taskItems[1].Status);

        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                _taskItems[1].Id, 
                _userId, 
                _cancellationToken))
            .ReturnsAsync(_taskItems[1]);

        var service = CreateService();

        // Act
        await service.CompletedAsync(_taskItems[1].Id, _cancellationToken);

        // Assert
        Assert.Equal(Status.Completed, _taskItems[1].Status);

        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
    }
    
    [Fact]
    public async Task CompletedAsync_ShouldThrowNotFoundException_WhenTaskDoesNotExist()
    {
        // Arrange
        var taskItemId = Guid.NewGuid();
        
        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId, 
                _userId,
                _cancellationToken))
            .ReturnsAsync((TaskItem?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.CompletedAsync(taskItemId, _cancellationToken));

        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }
    #endregion
    
    #region Delete
    [Fact]
    public async Task DeleteAsync_ShouldDeleteTask()
    {
        // Arrange
        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                _taskItems[1].Id, 
                _userId, 
                _cancellationToken))
            .ReturnsAsync(_taskItems[1]);

        var service = CreateService();
        
        // Act
        await service.DeleteAsync(_taskItems[1].Id, _cancellationToken);

        // Assert
        _taskItemRepositoryMock.Verify(
            x => x.Remove(_taskItems[1]),
            Times.Once);

        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenTaskNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var taskItemId = Guid.NewGuid();
        
        _taskItemRepositoryMock
            .Setup(x => x.GetByIdAsync(
                taskItemId, 
                _userId,
                _cancellationToken))
            .ReturnsAsync((TaskItem?)null);

        var service = CreateService();
        
        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.DeleteAsync(taskItemId, _cancellationToken));

        _taskItemRepositoryMock.Verify(
            x => x.Remove(It.IsAny<TaskItem>()),
            Times.Never);
        
        _taskItemRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }
    #endregion
}