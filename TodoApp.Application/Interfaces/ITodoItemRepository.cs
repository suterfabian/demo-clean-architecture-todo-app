using TodoApp.Domain.Entities;

namespace TodoApp.Application.Interfaces;

public interface ITodoItemRepository
{
    Task<IEnumerable<TodoItem>> GetAllItemsAsync();

    Task<IEnumerable<TodoItem>> GetItemsByListIdAsync(int todoListId);

    Task<TodoItem?> GetTodoItemByIdAsync(int todoItemId);

    Task AddTodoItemAsync(TodoItem todoItem);

    Task UpdateTodoItemAsync(TodoItem todoItem);

    Task DeleteTodoItemAsync(int todoItemId);
}
