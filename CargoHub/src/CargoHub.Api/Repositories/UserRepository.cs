using CargoHub.Api.Data;
using CargoHub.Api.Models;

namespace CargoHub.Api.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByUsernameAsync(string username)
        => (await FindAsync(u => u.Username == username)).FirstOrDefault();
}