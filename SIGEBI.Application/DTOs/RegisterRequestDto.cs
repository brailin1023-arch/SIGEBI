using System;

namespace SIGEBI.Application.DTOs;

public class RegisterRequestDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    // Optional RoleId to allow specifying role during registration (nullable)
    public Guid? RoleId { get; set; }
}
