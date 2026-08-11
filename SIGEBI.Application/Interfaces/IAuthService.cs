using SIGEBI.Application.DTOs;
using UserEntity = SIGEBI.Model.Entities.User;

namespace SIGEBI.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(string email, string password);

    Task<UserEntity> RegisterAsync(RegisterRequestDto request);
}
