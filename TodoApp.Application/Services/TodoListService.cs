using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Services;

public class TodoListService : ITodoListService
{
    private readonly ITodoListRepository _todoListRepository;

    public TodoListService(ITodoListRepository todoListRepository)
    {
        _todoListRepository = todoListRepository;
    }

    public async Task AddListAsync(TodoList todoList) =>
        await _todoListRepository.AddListAsync(todoList);

    public async Task DeleteListAsync(int todoListId) =>
        await _todoListRepository.DeleteListAsync(todoListId);

    public async Task<IEnumerable<TodoList>> GetAllListsAsync() =>
        await _todoListRepository.GetAllListsAsync();

    public async Task<TodoList> GetListByListIdAsync(int listId) =>
        await _todoListRepository.GetListByListIdAsync(listId);

    public async Task<IEnumerable<TodoList>> GetListsByUserIdAsync(int userId) =>
        await _todoListRepository.GetListsByUserIdAsync(userId);

    public Task UpdateListAsync(TodoList todoList) => throw new NotImplementedException();
}
