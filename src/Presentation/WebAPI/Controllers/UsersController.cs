using Application.DTOs.User;
using Application.Interfaces.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiVersion(1.0)]
[Authorize]
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
    }
    
    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        var user = await _userService.GetCurrentUserAsync(cancellationToken);

        if (user == null)
            return NotFound();

        return Ok(user);
    }
    
    [HttpPut("me")]
    public async Task<IActionResult> UpdateAsync(UpdateUserDTO dto, CancellationToken cancellationToken)
    {
        await _userService.UpdateAsync(dto, cancellationToken);
        
        return NoContent();
    }
    
    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDTO dto, CancellationToken cancellationToken)
    {
        await _userService.ChangePasswordAsync(dto, cancellationToken);

        return NoContent();
    }

    [HttpDelete("me")]
    public async Task<IActionResult> DeleteAsync(CancellationToken cancellationToken)
    {
        await _userService.DeleteAsync(cancellationToken);
        
        return NoContent();
    }
}