using CargoHub.Api.Dtos;

namespace CargoHub.Api.Services;

public interface IAuthService
{
    Task RegisterAsync(RegisterUserDto dto);
    Task<AuthResponseDto> LoginAsync(LoginUserDto dto);
}