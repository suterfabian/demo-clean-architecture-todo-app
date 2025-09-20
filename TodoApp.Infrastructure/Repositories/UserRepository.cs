using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _appDbContex;

    public UserRepository(AppDbContext appDbContex)
    {
        _appDbContex = appDbContex;
    }

    public async Task AddUserAsync(User user)
    {
        _appDbContex.Users.Add(user);
        await _appDbContex.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int userId)
    {
        var user = await _appDbContex.Users.FindAsync(userId);
        if (user is not null)
        {
            _appDbContex.Users.Remove(user);
            await _appDbContex.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync() =>
        await _appDbContex.Users.ToListAsync();

    public async Task<User?> GetUserByUserIdAsync(int userId) =>
        await _appDbContex.Users.FindAsync(userId);

    public async Task UpdateUserAsync(User user)
    {
        _appDbContex.Users.Update(user);
        await _appDbContex.SaveChangesAsync();
    }
}
