using System.ComponentModel.DataAnnotations;

namespace Usermanagment.Web.Models;

public sealed class UserViewModel
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class CreateUserViewModel
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "User";

    public bool IsActive { get; set; } = true;
}

public sealed class EditUserViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [MinLength(8)]
    public string? Password { get; set; }

    [Required]
    public string Role { get; set; } = "User";

    public bool IsActive { get; set; }
}

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAtUtc, string Role);
