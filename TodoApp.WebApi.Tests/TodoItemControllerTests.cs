using Microsoft.AspNetCore.Mvc;
using Moq;
using TodoApp.Application.Interfaces;
using TodoApp.Domain.Entities;
using TodoApp.WebApi.Controllers;
using Xunit;

namespace TodoApp.WebApi.Tests;
public class TodoItemControllerTests
{
    private readonly Mock<ITodoItemService> _mockService;
    private readonly TodoItemController _controller;


    public TodoItemControllerTests()
    {
        _mockService = new Mock<ITodoItemService>();
        _controller = new TodoItemController(_mockService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResult_WithItems()
    {
        // Arrange
        var items = new List<TodoItem>
        {
            new() { TodoItemId = 1, Title = "Task 1", Description = "Description 1" },
            new() { TodoItemId = 2, Title = "Task 2", Description = "Description 2" },
        };

        _mockService
            .Setup(service => service.GetAllItemsAsync())
            .ReturnsAsync(items);

        // Acts
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedItems = Assert.IsType<List<TodoItem>>(okResult.Value);
        Assert.Equal(2, returnedItems.Count);
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WithItem()
    {
        // Arrange
        var item = new TodoItem { TodoItemId = 1, Title = "Task 1", Description = "Description 1" };

        _mockService
            .Setup(service => service.GetTodoItemByIdAsync(1))
            .ReturnsAsync(item);

        // Acts
        var result = await _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedItem = Assert.IsType<TodoItem>(okResult.Value);
        Assert.NotNull(returnedItem);
        Assert.Equal("Task 1", returnedItem.Title);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtActionResult()
    {
        // Arrange
        var newItem = new TodoItem { TodoItemId = 3, Title = "Task 3", Description = "Description 3" };

        // Acts
        var result = await _controller.Create(newItem);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.NotNull(createdResult);
        Assert.Equal("GetById", createdResult.ActionName);
        Assert.NotNull(createdResult.RouteValues);
        Assert.Equal(newItem.TodoItemId, createdResult.RouteValues["todoItemId"]);
    }

    [Fact]
    public async Task Update_ReturnsNoContent()
    {
        // Arrange
        var item = new TodoItem { TodoItemId = 3, Title = "Task 3", Description = "Description 3" };

        // Acts
        var result = await _controller.Update(3, item);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        // Arrange
        var itemId = 1;

        // Acts
        var result = await _controller.Delete(itemId);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }
}
