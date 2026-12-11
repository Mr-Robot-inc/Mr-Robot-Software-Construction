using CargoHub.Api.Models;

namespace CargoHub.Api.Services;

public interface ITokenService
{
    string CreateToken(User user);
}