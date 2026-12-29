using Application.DTOs.User;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Moq;

namespace Application.UnitTest.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock = new ();
    private readonly Mock<IPasswordHasherService> _passwordHasherServiceMock = new ();
    private readonly Mock<IMapper> _mapperMock = new ();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new ();
    private readonly List<User> _users;
    private readonly CancellationToken _cancellationToken = CancellationToken.None;

    public UserServiceTests()
    {
        _users = 
        [
            new User("User1","user1@gmail.com", "593922"),
            new User("User2","user2@gmail.com", "123456")
        ];
    }

    private UserService CreateService()
    {
        return new UserService(
            _userRepositoryMock.Object,
            _passwordHasherServiceMock.Object,
            _mapperMock.Object,
            _currentUserServiceMock.Object);
    }
    
    #region Register
    [Fact]
    public async Task RegisterAsync_ShouldCreateUser()
    {
        // Arrange
        var dto = new RegisterUserDTO
        {
            Username = "User",
            Email = "user@gmail.com",
            Password = "3125534"
        };
        
        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(dto.Email, _cancellationToken))
            .ReturnsAsync((User?)null);
        
        _passwordHasherServiceMock
            .Setup(x => x.Hash(dto.Password))
            .Returns(dto.Password);

        var service = CreateService();
        
        // Act
        await service.RegisterAsync(dto, _cancellationToken);
        
        // Assert
        _userRepositoryMock.Verify(
            x => x.Add(It.Is<User>(user => 
                user.Username == dto.Username &&
                user.Email == dto.Email && 
                user.PasswordHash == dto.Password
            )), 
            Times.Once);
        
        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrow_WhenEmailAlreadyExists()
    {
        // Arrange
        var dto = new RegisterUserDTO
        {
            Username = "User",
            Email = "user1@gmail.com",
            Password = "3125534"
        };
        
        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(dto.Email, _cancellationToken))
            .ReturnsAsync(_users[0]);
        
        _passwordHasherServiceMock
            .Setup(x => x.Hash(dto.Password))
            .Returns(dto.Password);
        
        var service = CreateService();
        
        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>( () => service.RegisterAsync(dto, _cancellationToken));

        _userRepositoryMock.Verify(x => x.SaveAsync(_cancellationToken), Times.Never);
    }
    #endregion
    
    #region Authentication
    
    [Fact]
    public async Task AuthenticateAsync_ShouldReturnNull_WhenPasswordIsInvalid()
    {
        // Arrange
        var dto = new LoginUserDTO
        {
            Email = _users[1].Email,
            Password = "WrongPassword"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(dto.Email, _cancellationToken))
            .ReturnsAsync(_users[1]);

        _passwordHasherServiceMock
            .Setup(x => x.Verify(dto.Password, _users[1].PasswordHash))
            .Returns(false);

        var service = CreateService();

        // Act
        var result = await service.AuthenticateAsync(dto, _cancellationToken);

        // Assert
        Assert.Null(result);

        _userRepositoryMock.Verify(
            x => x.GetByEmailAsync(dto.Email, _cancellationToken),
            Times.Once);

        _passwordHasherServiceMock.Verify(
            x => x.Verify(dto.Password, _users[1].PasswordHash),
            Times.Once);
    }
    
    [Fact]
    public async Task AuthenticateAsync_ShouldReturnUser_WhenCredentialsAreValid()
    {
        // Arrange
        var dto = new LoginUserDTO()
        {
            Email = _users[0].Email,
            Password = _users[0].PasswordHash
        };
        
        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(_users[0].Email, _cancellationToken))
            .ReturnsAsync(_users[0]);

        _passwordHasherServiceMock
            .Setup(x => x.Verify(dto.Password, _users[0].PasswordHash))
            .Returns(true);
        
        var service = CreateService();
        
        // Act
        var result = await service.AuthenticateAsync(dto, _cancellationToken);

        // Assert
        Assert.Equal(_users[0].Email, result?.Email);
        Assert.Equal(_users[0].PasswordHash, result?.PasswordHash);
    }
    
    [Fact]
    public async Task AuthenticateAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var dto = new LoginUserDTO
        {
            Email = "unknown@gmail.com",
            Password = "123456"
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(dto.Email, _cancellationToken))
            .ReturnsAsync((User?)null);

        var service = CreateService();

        // Act
        var result = await service.AuthenticateAsync(dto, _cancellationToken);

        // Assert
        Assert.Null(result);

        _userRepositoryMock.Verify(
            x => x.GetByEmailAsync(dto.Email, _cancellationToken),
            Times.Once);

        _passwordHasherServiceMock.Verify(
            x => x.Verify(
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);
    }

    [Theory]
    [InlineData("user2@gmail.com", "3333333")]
    [InlineData("userFail@gmail.com", "123456")]
    public async Task AuthenticateAsync_ShouldReturnNull_WhenCredentialsAreInvalid(string email, string password)
    {
        // Arrange
        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(email, _cancellationToken))
            .ReturnsAsync((User?)null);
        
        var service = CreateService();

        // Act & Assert
        var result = await service.AuthenticateAsync(
            new LoginUserDTO
            {
                Email = email,
                Password = password
            }, 
            _cancellationToken);

        Assert.Null(result);
    }
    #endregion

    #region GetCurrentUser
    [Fact]
    public async Task GetCurrentUserAsync_ShouldReturnCurrentUser()
    {
        //Arrange
        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_users[1].Id);
        
        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(_users[1].Id, _cancellationToken))
            .ReturnsAsync(_users[1]);
        
        _mapperMock
            .Setup(x => x.Map<UserDTO>(_users[1]))
            .Returns(new UserDTO()
            {
                Id = _users[1].Id,
                Username = _users[1].Username,
                Email = _users[1].Email
            });
        
        var service = CreateService();
        
        // Act
        var result = await service.GetCurrentUserAsync(_cancellationToken);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(_users[1].Id, result.Id);
    }
    
    [Fact]
    public async Task GetCurrentUserAsync_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, _cancellationToken))
            .ReturnsAsync((User?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.GetCurrentUserAsync(_cancellationToken));
    }
    #endregion

    #region Update
    [Fact]
    public async Task UpdateAsync_ShouldUpdateUser()
    {
        // Arrange
        var dto = new UpdateUserDTO()
        {
            Email = "NewUserEmail@gmail.com",
            Username = "NewUsername"
        };
        
        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_users[0].Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(_users[0].Id, _cancellationToken))
            .ReturnsAsync(_users[0]);

        var service = CreateService();

        // Act
        await service.UpdateAsync(dto, _cancellationToken);

        // Assert
        Assert.Equal(dto.Email, _users[0].Email);
        Assert.Equal(dto.Username, _users[0].Username);
        
        _userRepositoryMock.Verify(x => x.SaveAsync(_cancellationToken), Times.Once);
    }
    
    [Fact]
    public async Task UpdateAsync_ShouldAllowSameEmail_WhenEmailBelongsToCurrentUser()
    {
        // Arrange
        var dto = new UpdateUserDTO
        {
            Username = "UpdatedUsername",
            Email = _users[0].Email
        };

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_users[0].Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(_users[0].Id, _cancellationToken))
            .ReturnsAsync(_users[0]);

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(dto.Email, _cancellationToken))
            .ReturnsAsync(_users[0]);

        var service = CreateService();

        // Act
        await service.UpdateAsync(dto, _cancellationToken);

        // Assert
        Assert.Equal(dto.Username, _users[0].Username);
        Assert.Equal(dto.Email, _users[0].Email);

        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
    }
    
    [Fact]
    public async Task UpdateAsync_ShouldThrowConflictException_WhenEmailAlreadyExists()
    {
        // Arrange
        var dto = new UpdateUserDTO
        {
            Username = "NewUsername",
            Email = _users[1].Email
        };

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_users[0].Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(_users[0].Id, _cancellationToken))
            .ReturnsAsync(_users[0]);

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(dto.Email, _cancellationToken))
            .ReturnsAsync(_users[1]);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => service.UpdateAsync(dto, _cancellationToken));

        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }
    
    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var dto = new UpdateUserDTO
        {
            Username = "UpdatedUsername",
            Email = "updated@gmail.com"
        };

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, _cancellationToken))
            .ReturnsAsync((User?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.UpdateAsync(dto, _cancellationToken));

        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }
    #endregion

    #region ChangePassword
    [Fact]
    public async Task ChangePasswordAsync_ShouldChangePassword()
    {
        // Arrange
        var oldPasswordHash = _users[0].PasswordHash;
        
        var dto = new ChangePasswordDTO
        {
            CurrentPassword = "593922",
            NewPassword = "31288873"
        };

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_users[0].Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(_users[0].Id, _cancellationToken))
            .ReturnsAsync(_users[0]);

        _passwordHasherServiceMock
            .Setup(x => x.Verify(
                dto.CurrentPassword,
                oldPasswordHash))
            .Returns(true);

        _passwordHasherServiceMock
            .Setup(x => x.Hash(dto.NewPassword))
            .Returns("new-password-hash");

        var service = CreateService();

        // Act
        await service.ChangePasswordAsync(dto, _cancellationToken);

        // Assert
        Assert.Equal(
            "new-password-hash",
            _users[0].PasswordHash);
        
        _passwordHasherServiceMock.Verify(
            x => x.Verify(
                dto.CurrentPassword,
                oldPasswordHash),
            Times.Once);

        _passwordHasherServiceMock.Verify(
            x => x.Hash(dto.NewPassword),
            Times.Once);

        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Once);
    }
    
    
    [Fact]
    public async Task ChangePasswordAsync_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();

        var dto = new ChangePasswordDTO
        {
            CurrentPassword = "CurrentPassword123",
            NewPassword = "NewPassword123"
        };

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, _cancellationToken))
            .ReturnsAsync((User?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.ChangePasswordAsync(dto, _cancellationToken));

        _passwordHasherServiceMock.Verify(
            x => x.Verify(
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);

        _passwordHasherServiceMock.Verify(
            x => x.Hash(It.IsAny<string>()),
            Times.Never);

        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }

    
    [Fact]
    public async Task ChangePasswordAsync_ShouldThrowInvalidCredentialsException_WhenCurrentPasswordIsIncorrect()
    {
        // Arrange
        var dto = new ChangePasswordDTO
        {
            CurrentPassword = "WrongPassword",
            NewPassword = "NewPassword123"
        };

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_users[0].Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(_users[0].Id, _cancellationToken))
            .ReturnsAsync(_users[0]);

        _passwordHasherServiceMock
            .Setup(x => x.Verify(dto.CurrentPassword, _users[0].PasswordHash))
            .Returns(false);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<InvalidCredentialsException>(
            () => service.ChangePasswordAsync(dto, _cancellationToken));

        _passwordHasherServiceMock.Verify(
            x => x.Hash(It.IsAny<string>()),
            Times.Never);

        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }
    #endregion

    #region Delete
    [Fact]
    public async Task DeleteAsync_ShouldDeleteUser()
    {
        // Arrange
        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(_users[0].Id);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(_users[0].Id, _cancellationToken))
            .ReturnsAsync(_users[0]);

        var service = CreateService();

        // Act
        await service.DeleteAsync(_cancellationToken);

        // Assert
        _userRepositoryMock.Verify(
            x => x.RemoveUser(_users[0]), 
            Times.Once);
        
        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken), 
            Times.Once);
    }
    
    
    [Fact]
    public async Task DeleteAsync_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _currentUserServiceMock
            .Setup(x => x.UserId)
            .Returns(userId);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, _cancellationToken))
            .ReturnsAsync((User?)null);

        var service = CreateService();

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(
            () => service.DeleteAsync(_cancellationToken));

        _userRepositoryMock.Verify(
            x => x.RemoveUser(It.IsAny<User>()),
            Times.Never);

        _userRepositoryMock.Verify(
            x => x.SaveAsync(_cancellationToken),
            Times.Never);
    }
    #endregion
}