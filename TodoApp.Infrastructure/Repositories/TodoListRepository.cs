using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Infrastructure.Repositories;

public class TodoListRepository : ITodoListRepository
{
    private readonly AppDbContext _appDbContex;

    public TodoListRepository(AppDbContext appDbContex)
    {
        _appDbContex = appDbContex;
    }

    public async Task AddListAsync(TodoList todoList)
    {
        _appDbContex.Add(todoList);
        await _appDbContex.SaveChangesAsync();
    }

    public async Task DeleteListAsync(int todoListId)
    {
        var list = await _appDbContex.TodoLists.FindAsync(todoListId);
        if (list is not null)
        {
            _appDbContex.TodoLists.Remove(list);
            await _appDbContex.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<TodoList>> GetAllListsAsync() =>
        await _appDbContex.TodoLists.ToListAsync();

    public async Task<TodoList?> GetListByListIdAsync(int listId) =>
        await _appDbContex.TodoLists.FindAsync(listId);

    public Task<IEnumerable<TodoList>> GetListsByUserIdAsync(int userId) => throw new NotImplementedException();

    public async Task UpdateListAsync(TodoList todoList)
    {
        _appDbContex.TodoLists.Update(todoList);
        await _appDbContex.SaveChangesAsync();
    }
}
