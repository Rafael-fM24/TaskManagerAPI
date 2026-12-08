using Application.DTOs.User;
using Domain.Entities;

namespace Application.Interfaces.Services;

public interface IUserService
{
    Task RegisterAsync(RegisterUserDTO dto, CancellationToken cancellationToken);

    Task<User?> AuthenticateAsync(LoginUserDTO dto, CancellationToken cancellationToken);
    
    Task<UserDTO?> GetCurrentUserAsync(CancellationToken cancellationToken);
    
    Task UpdateAsync(UpdateUserDTO dto, CancellationToken cancellationToken);

    Task DeleteAsync(CancellationToken cancellationToken);

    Task ChangePasswordAsync(ChangePasswordDTO dto, CancellationToken cancellationToken);
}