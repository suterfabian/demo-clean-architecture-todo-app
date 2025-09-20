using TodoApp.Domain.Entities;

namespace TodoApp.Application.Interfaces;

public interface ITodoListRepository
{
    Task<IEnumerable<TodoList>> GetAllListsAsync();

    Task<IEnumerable<TodoList>> GetListsByUserIdAsync(int userId);

    Task<TodoList?> GetListByListIdAsync(int listId);

    Task AddListAsync(TodoList todoList);

    Task UpdateListAsync(TodoList todoList);

    Task DeleteListAsync(int todoListId);
}
