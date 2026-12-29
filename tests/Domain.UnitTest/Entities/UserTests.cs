using Domain.Entities;
using Domain.Exceptions;

namespace Domain.UnitTest.Entities;

public class UserTests
{
    private readonly User _user = new(
        "Username", 
        "UserEmail@gmail.com", 
        "Password593");
    
    #region Constructor
    [Fact]
    public void Constructor_ShouldInitializeProperties()
    {
        // Arrange
        var userName = "User";
        var userEmail = "User@gmail.com";
        var passwordHash = "112233445566";

        // Act
        var user = new User(
            userName,
            userEmail,
            passwordHash);
        
        // Assert
        Assert.Equal(userName, user.Username);
        Assert.Equal(userEmail, user.Email);
        Assert.Equal(passwordHash, user.PasswordHash);
    }

    [Fact]
    public void Constructor_ShouldGenerateId()
    {
        // Act
        var user = new User(
            "User",
            "User@gmail.com",
            "Password593");

        // Assert
        Assert.NotEqual(Guid.Empty, user.Id);
    }
    
    [Fact]
    public void Constructor_ShouldThrowDomainException_WhenUsernameExceeds50Characters()
    {
        // Arrange
        var username = new string('A', 51);

        // Act
        var action = () => new User(
            username,
            "user@gmail.com",
            "PasswordHash");

        // Assert
        Assert.Throws<DomainException>(action);
    }
    
    [Fact]
    public void Constructor_ShouldThrowDomainException_WhenEmailExceeds254Characters()
    {
        // Arrange
        var email = new string('a', 255);

        // Act
        var action = () => new User(
            "Username",
            email,
            "PasswordHash");

        // Assert
        Assert.Throws<DomainException>(action);
    }
    #endregion

    #region Update
    [Fact]
    public void Update_ShouldUpdateUsernameAndEmail()
    {
        // Arrange
        var userName = "NewUser";
        var userEmail = "NewUserEmail@gmail.com";
        
        // Act
        _user.Update(userName, userEmail);
        
        // Assert
        Assert.Equal(userName, _user.Username);
        Assert.Equal(userEmail, _user.Email);
    }

    [Fact]
    public void Update_ShouldUpdateEmail()
    {
        // Arrange
        var originalUserName = _user.Username;
        var userEmail = "NewUserEmail@gmail.com";
        
        // Act
        _user.Update(_user.Username, userEmail);
        
        // Assert
        Assert.Equal(originalUserName, _user.Username);
        Assert.Equal(userEmail, _user.Email);
    }

    [Fact]
    public void Update_ShouldUpdateUserName()
    {
        // Arrange
        var userName = "NewUser";
        var originalEmail = _user.Email;

        _user.Update(userName, originalEmail);

        // Assert
        Assert.Equal(userName, _user.Username);
        Assert.Equal(originalEmail, _user.Email);
    }

    [Theory]
    [InlineData("NewUser", null)]
    [InlineData("NewUser", "")]
    [InlineData("NewUser", " ")]
    [InlineData("NewUser", "\t")]
    [InlineData(null, "NewUserEmail@gmail.com")]
    [InlineData("", "NewUserEmail@gmail.com")]
    [InlineData(" ", "NewUserEmail@gmail.com")]
    [InlineData("\t", "NewUserEmail@gmail.com")]
    public void Update_ShouldThrowDomainException_WhenNullWhiteSpace(string username, string email)
    {
        // Act
        var action = () => _user.Update(username, email);
        
        // Assert
        Assert.Throws<DomainException>(action);
    }
    #endregion
    
    #region ChangePassword
    [Fact]
    public void ChangePassword_ShouldChangePassword()
    {
        // Arrange
        var passwordHash = "593978";
         
        // Act
        _user.ChangePassword(passwordHash);
        
        // Assert
        Assert.Equal(passwordHash, _user.PasswordHash);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void ChangePassword_ShouldThrowDomainException_WhenPasswordHashIsNullOrWhiteSpace(string password)
    {
        // Act
        var action = () => _user.ChangePassword(password);
        
        // Assert
        Assert.Throws<DomainException>(action);
    }
    #endregion
}