using Microsoft.AspNetCore.Mvc;
using Usermanagment.Models;
using Usermanagment.Services;

namespace Usermanagment.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request.Username, request.Password, cancellationToken);

        return result is null
            ? Unauthorized(new { message = "Invalid username or password." })
            : Ok(result);
    }
}
