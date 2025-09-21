using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;

namespace TodoApp.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        var result = await _userService.GetAllUsersAsync();
        return Ok(result);
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<TodoItem>> GetById(int userId)
    {
        var user = await _userService.GetUserByUserIdAsync(userId);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpPost]
    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create(User user)
    {
        await _userService.AddUserAsync(user);
        return CreatedAtAction(nameof(GetById), new { id = user.UserId, user });
    }

    [HttpPut("{userId}")]
    public async Task<ActionResult> Update(int userId, User user)
    {
        if (userId != user.UserId)
        {
            return BadRequest();
        }
        await _userService.UpdateUserAsync(user);
        return NoContent();
    }

    [HttpDelete("{userId}")]
    public async Task<ActionResult> Delete(int userId)
    {
        await _userService.DeleteUserAsync(userId);
        return NoContent();
    }
}
