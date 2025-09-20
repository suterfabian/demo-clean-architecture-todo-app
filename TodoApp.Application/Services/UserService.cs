using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Services;
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task AddUserAsync(User user) =>
        await _userRepository.AddUserAsync(user);

    public async Task DeleteUserAsync(int userId) =>
        await _userRepository.DeleteUserAsync(userId);

    public async Task<IEnumerable<User>> GetAllUsersAsync() =>
        await _userRepository.GetAllUsersAsync();

    public async Task<User?> GetUserByUserIdAsync(int userId) =>
        await _userRepository.GetUserByUserIdAsync(userId);

    public async Task UpdateUserAsync(User user) =>
        await _userRepository.UpdateUserAsync(user);
}
