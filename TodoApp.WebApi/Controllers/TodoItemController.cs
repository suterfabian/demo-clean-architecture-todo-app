using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoItemController : ControllerBase
{
    private readonly ITodoItemService _todoItemService;

    public TodoItemController(ITodoItemService todoItemService)
    {
        _todoItemService = todoItemService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll()
    {
        var result = await _todoItemService.GetAllItemsAsync();
        return Ok(result);
    }

    [HttpGet("{todoItemId}")]
    public async Task<ActionResult<TodoItem>> GetById(int todoItemId)
    {
        var todoItem = await _todoItemService.GetTodoItemByIdAsync(todoItemId);
        if (todoItem == null)
        {
            return NotFound();
        }
        return Ok(todoItem);
    }

    [HttpPost]
    /// <summary>
    /// Erstellt ein neues Todo-Item.
    /// </summary>
    /// <param name="todoItem">Das zu erstellende Todo-Item.</param>
    /// <returns>Das erstellte Objekt mit Location-Header.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(TodoItem), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create(TodoItem todoItem)
    {
        await _todoItemService.AddTodoItemAsync(todoItem);
        return CreatedAtAction(nameof(GetById), new { todoItemId = todoItem.TodoItemId }, todoItem);
    }

    [HttpPut("{todoItemId}")]
    public async Task<ActionResult> Update(int todoItemId, TodoItem todoItem)
    {
        if (todoItemId != todoItem.TodoItemId)
        {
            return BadRequest();
        }
        await _todoItemService.UpdateTodoItemAsync(todoItem);
        return NoContent();
    }

    [HttpDelete("{todoItemId}")]
    public async Task<ActionResult> Delete(int todoItemId)
    {
        await _todoItemService.DeleteTodoItemAsync(todoItemId);
        return NoContent();
    }
}
