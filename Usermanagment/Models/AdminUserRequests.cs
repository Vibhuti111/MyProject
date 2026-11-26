using System.ComponentModel.DataAnnotations;

namespace Usermanagment.Models;

public sealed class CreateUserRequest
{
    [Required, StringLength(100, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public sealed class UpdateUserRequest
{
    [StringLength(100, MinimumLength = 3)]
    public string? Username { get; set; }

    [MinLength(8)]
    public string? Password { get; set; }

    public string? Role { get; set; }

    public bool? IsActive { get; set; }
}
