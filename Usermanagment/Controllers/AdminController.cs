using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Usermanagment.Data;
using Usermanagment.Models;

namespace Usermanagment.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public sealed class AdminController(
    ApplicationDbContext dbContext,
    IPasswordHasher<User> passwordHasher) : ControllerBase
{
    private static readonly string[] SupportedRoles = ["Admin", "User"];

    [HttpGet]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .Select(user => new
            {
                user.Id,
                user.Username,
                user.Role,
                user.IsActive
            })
            .ToListAsync(cancellationToken);

        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUser(int id, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.AsNoTracking().SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var role = NormalizeRole(request.Role);
        if (role is null)
        {
            return BadRequest(new { message = "Role must be Admin or User." });
        }

        if (await dbContext.Users.AnyAsync(user => user.Username == request.Username, cancellationToken))
        {
            return Conflict(new { message = "Username is already in use." });
        }

        var user = new User
        {
            Username = request.Username,
            Role = role,
            IsActive = request.IsActive,
            PasswordHash = string.Empty
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, ToResponse(user));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        if (request.Username is not null && request.Username != user.Username &&
            await dbContext.Users.AnyAsync(candidate => candidate.Username == request.Username && candidate.Id != id, cancellationToken))
        {
            return Conflict(new { message = "Username is already in use." });
        }

        if (request.Role is not null)
        {
            var role = NormalizeRole(request.Role);
            if (role is null)
            {
                return BadRequest(new { message = "Role must be Admin or User." });
            }

            user.Role = role;
        }

        if (request.Username is not null)
        {
            user.Username = request.Username;
        }

        if (request.Password is not null)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        }

        if (request.IsActive.HasValue)
        {
            user.IsActive = request.IsActive.Value;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(ToResponse(user));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id, CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(currentUserId, out var authenticatedUserId) && authenticatedUserId == id)
        {
            return BadRequest(new { message = "You cannot delete your own account." });
        }

        var user = await dbContext.Users.SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        dbContext.Users.Remove(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static string? NormalizeRole(string role)
    {
        return SupportedRoles.FirstOrDefault(supportedRole =>
            string.Equals(supportedRole, role, StringComparison.OrdinalIgnoreCase));
    }

    private static object ToResponse(User user) => new
    {
        user.Id,
        user.Username,
        user.Role,
        user.IsActive
    };
}
