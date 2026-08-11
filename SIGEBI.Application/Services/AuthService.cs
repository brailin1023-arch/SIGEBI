using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SIGEBI.Application.DTOs;
using SIGEBI.Application.Interfaces;
using SIGEBI.Persistence.Context;
using UserEntity = SIGEBI.Model.Entities.User;
using RoleEntity = SIGEBI.Model.Entities.Role;

namespace SIGEBI.Application.Services;

public class AuthService : IAuthService
{
    private readonly SchoolContext _context;
    private readonly IConfiguration _configuration;

    public AuthService(
        SchoolContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto?> LoginAsync(
        string email,
        string password)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            return null;
        }

        var verified = BCrypt.Net.BCrypt.Verify(
            password,
            user.PasswordHash);

        if (!verified)
        {
            return null;
        }

        var jwtSection = _configuration.GetSection("JwtSettings");

        var secret = jwtSection["Secret"];
        var issuer = jwtSection["Issuer"];
        var audience = jwtSection["Audience"];

        var expiryMinutes =
            int.TryParse(
                jwtSection["ExpiryMinutes"],
                out var minutes)
            ? minutes
            : 60;

        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                "JwtSettings:Secret no está configurado.");
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secret));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var roleName = user.Role?.Name ?? string.Empty;

        var claims = new List<Claim>
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()),

            new Claim(
                JwtRegisteredClaimNames.Email,
                user.Email),

            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new Claim(
                ClaimTypes.Email,
                user.Email),

            new Claim(
                ClaimTypes.Role,
                roleName)
        };

        var expiration = DateTime.UtcNow.AddMinutes(
            expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiration,
            signingCredentials: credentials);

        var tokenHandler = new JwtSecurityTokenHandler();

        var jwt = tokenHandler.WriteToken(token);

        return new AuthResponseDto
        {
            Token = jwt,
            Expiration = expiration,
            UserId = user.Id,
            Email = user.Email,
            Role = roleName
        };
    }

    public async Task<UserEntity> RegisterAsync(
        RegisterRequestDto request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.FirstName))
        {
            throw new ArgumentException(
                "FirstName es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.LastName))
        {
            throw new ArgumentException(
                "LastName es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.UserName))
        {
            throw new ArgumentException(
                "UserName es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException(
                "Email es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ArgumentException(
                "Password es requerido.");
        }

        // Verificar si el correo ya existe.
        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == request.Email);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "Ya existe un usuario registrado con ese correo.");
        }

        // Verificar si el nombre de usuario ya existe.
        var usernameExists = await _context.Users
            .AnyAsync(u => u.UserName == request.UserName);

        if (usernameExists)
        {
            throw new InvalidOperationException(
                "Ya existe un usuario con ese nombre de usuario.");
        }

        Guid roleId;

        // Si se proporciona RoleId, verificar que realmente exista.
        if (request.RoleId.HasValue &&
            request.RoleId.Value != Guid.Empty)
        {
            var requestedRole = await _context.Roles
                .FirstOrDefaultAsync(
                    r => r.Id == request.RoleId.Value);

            if (requestedRole == null)
            {
                throw new InvalidOperationException(
                    "El RoleId proporcionado no existe.");
            }

            roleId = requestedRole.Id;
        }
        else
        {
            // Buscar el rol User.
            var defaultRole = await _context.Roles
                .FirstOrDefaultAsync(
                    r => r.Name == "User");

            // Si no existe, crear uno correctamente.
            if (defaultRole == null)
            {
                defaultRole = new RoleEntity
                {
                    Name = "User",
                    Description =
                        "Rol predeterminado para usuarios registrados.",
                    IsActive = true
                };

                _context.Roles.Add(defaultRole);

                await _context.SaveChangesAsync();
            }

            roleId = defaultRole.Id;
        }

        // Crear usuario.
        var user = new UserEntity
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    request.Password),
            RoleId = roleId
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return user;
    }
}