using Application.DTOs.User;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UserService(IUserRepository userRepository, IPasswordHasherService passwordHasher, IMapper mapper, ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    
    public async Task RegisterAsync(RegisterUserDTO dto, CancellationToken cancellationToken)
    {
        var userExists = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);

        if (userExists != null)
            throw new ConflictException("User already exists");

        var passwordHash = _passwordHasher.Hash(dto.Password);

        var user = new User(
            dto.Username,
            dto.Email,
            passwordHash
        );
        
        _userRepository.Add(user);
        
        await _userRepository.SaveAsync(cancellationToken);
    }

    public async Task<User?> AuthenticateAsync(LoginUserDTO dto, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);

        if (user == null)
            return null;

        var passwordValid = _passwordHasher.Verify(
            dto.Password,
            user.PasswordHash
        );

        if (!passwordValid)
            return null;

        return user;
    }

    public async Task<UserDTO?> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if(user == null)
            throw new NotFoundException("User not found");

        return _mapper.Map<UserDTO>(user);
    }

    public async Task UpdateAsync(UpdateUserDTO dto, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
            throw new NotFoundException("User not found");

        var existingUser = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);

        if (existingUser != null && existingUser.Id != userId)
            throw new ConflictException("Email already exists");

        user.Update(dto.Username, dto.Email);

        await _userRepository.SaveAsync(cancellationToken);
    }

    public async Task DeleteAsync(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        
        if(user == null)
            throw new NotFoundException("User not found");
        
        _userRepository.RemoveUser(user);
        await _userRepository.SaveAsync(cancellationToken);
    }

    public async Task ChangePasswordAsync(ChangePasswordDTO dto, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);

        if (user == null)
            throw new NotFoundException("User not found");

        if (!_passwordHasher.Verify(dto.CurrentPassword, user.PasswordHash))
            throw new InvalidCredentialsException(
                "Incorrect current password");

        var newHash = _passwordHasher.Hash(dto.NewPassword);

        user.ChangePassword(newHash);

        await _userRepository.SaveAsync(cancellationToken);
    }
}