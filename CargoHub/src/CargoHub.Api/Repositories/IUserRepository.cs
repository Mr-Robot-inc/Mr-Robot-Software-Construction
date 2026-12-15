using CargoHub.Api.Models;

namespace CargoHub.Api.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<Role?> GetRoleByNameAsync(string name);
}