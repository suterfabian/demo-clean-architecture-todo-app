using TodoApp.Domain.Entities;

namespace TodoApp.Application.Interfaces;

public interface ITodoItemService
{
    Task<IEnumerable<TodoItem>> GetAllItemsAsync();

    Task<TodoItem?> GetTodoItemByIdAsync(int todoItemId);

    // Task<IEnumerable<TodoItem>> GetItemsByListIdAsync(int todoListId);

    Task AddTodoItemAsync(TodoItem todoItem);

    Task UpdateTodoItemAsync(TodoItem todoItem);

    Task DeleteTodoItemAsync(int todoItemId);
}
