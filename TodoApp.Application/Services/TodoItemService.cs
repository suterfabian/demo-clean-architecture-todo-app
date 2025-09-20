using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Services;

internal class TodoItemService : ITodoItemService
{
    private readonly ITodoItemRepository _todoItemRepository;

    public TodoItemService(ITodoItemRepository todoItemRepository)
    {
        _todoItemRepository = todoItemRepository;
    }

    public async Task AddTodoItemAsync(TodoItem todoItem) =>
        await _todoItemRepository.AddTodoItemAsync(todoItem);

    public async Task DeleteTodoItemAsync(int todoItemId) =>
        await _todoItemRepository.DeleteTodoItemAsync(todoItemId);

    public async Task<IEnumerable<TodoItem>> GetAllItemsAsync() =>
        await _todoItemRepository.GetAllItemsAsync();

    public async Task<TodoItem?> GetTodoItemByIdAsync(int todoItemId) =>
        await _todoItemRepository.GetTodoItemByIdAsync(todoItemId);

    public async Task UpdateTodoItemAsync(TodoItem todoItem) =>
        await _todoItemRepository.UpdateTodoItemAsync(todoItem);
}
