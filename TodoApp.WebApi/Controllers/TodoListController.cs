using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoListController : ControllerBase
{
    private readonly ITodoListService _todoListService;

    public TodoListController(ITodoListService todoListService)
    {
        _todoListService = todoListService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoList>>> GetAll()
    {
        var result = await _todoListService.GetAllListsAsync();
        return Ok(result);
    }

    [HttpGet("{todoListId}")]
    public async Task<ActionResult<TodoList>> GetById(int todoListId)
    {
        var todoItem = await _todoListService.GetListByListIdAsync(todoListId);
        if (todoItem == null)
        {
            return NotFound();
        }
        return Ok(todoItem);
    }

    [HttpPost]
    [HttpPost]
    [ProducesResponseType(typeof(TodoList), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create(TodoList todoList)
    {
        await _todoListService.AddListAsync(todoList);
        return CreatedAtAction(nameof(GetById), new { id = todoList.TodoListId, todoList });
    }

    [HttpPut("{todoListId}")]
    public async Task<ActionResult> Update(int todoListId, TodoList todoList)
    {
        if (todoListId != todoList.TodoListId)
        {
            return BadRequest();
        }
        await _todoListService.UpdateListAsync(todoList);
        return NoContent();
    }

    [HttpDelete("{todoListId}")]
    public async Task<ActionResult> Delete(int todoListId)
    {
        await _todoListService.DeleteListAsync(todoListId);
        return NoContent();
    }
}
