using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories;

internal class TodoItemRepository : ITodoItemRepository
{
    private readonly AppDbContext _appDbContex;

    public TodoItemRepository(AppDbContext appDbContex)
    {
        _appDbContex = appDbContex;
    }

    public async Task AddTodoItemAsync(TodoItem todoItem)
    {
        _appDbContex.Add(todoItem);
        await _appDbContex.SaveChangesAsync();
    }

    public async Task DeleteTodoItemAsync(int todoItemId)
    {
        var todoItem = await _appDbContex.TodoItems.FindAsync(todoItemId);
        if (todoItem is not null)
        {
            _appDbContex.TodoItems.Remove(todoItem);
            await _appDbContex.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TodoItem>> GetAllItemsAsync() =>
        await _appDbContex.TodoItems.ToListAsync();

    public async Task<IEnumerable<TodoItem>> GetItemsByListIdAsync(int todoListId) =>
        await _appDbContex.TodoItems.Where(t => t.TodoListId == todoListId).ToListAsync();

    public async Task<TodoItem?> GetTodoItemByIdAsync(int todoItemId) =>
        await _appDbContex.TodoItems.FindAsync(todoItemId);

    public async Task UpdateTodoItemAsync(TodoItem todoItem)
    {
        _appDbContex.TodoItems.Update(todoItem);
        await _appDbContex.SaveChangesAsync();
    }
}
