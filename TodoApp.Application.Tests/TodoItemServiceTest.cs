using Moq;
using System.Text.Json;
using TodoApp.Application.Interfaces;
using TodoApp.Application.Services;
using TodoApp.Domain.Entities;
using Xunit;

namespace TodoApp.Application.Tests;

public class TodoItemServiceTest
{
    private readonly Mock<ITodoItemRepository> _mockItemRepository;
    private readonly TodoItemService _service;

    public TodoItemServiceTest()
    {
        _mockItemRepository = new Mock<ITodoItemRepository>();
        _service = new TodoItemService(_mockItemRepository.Object);
    }

    [Fact]
    public async Task GetAllItemsAsync_ReturnsItems()
    {
        // Arrange
        var expectedItems = new List<TodoItem>
        {
            new TodoItem { TodoItemId = 1, Title = "Task 1", Description = "Description 1" },
            new TodoItem { TodoItemId = 2, Title = "Task 2", Description = "Description 2" },
        };

        _mockItemRepository
            .Setup(repo => repo.GetAllItemsAsync())
            .ReturnsAsync(expectedItems);

        // Acts
        var result = await _service.GetAllItemsAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
        Assert.Equal(expectedItems, result);
    }

    [Fact]
    public async Task AddTodoItemAsync_CallsRepositoryMethod()
    {
        // Arrange
        var newItem = new TodoItem { TodoItemId = 1, Title = "Task 1", Description = "Description 1" };

        // Acts
        await _service.AddTodoItemAsync(newItem);

        // Assert
        _mockItemRepository.Verify(repo => repo.AddTodoItemAsync(newItem), Times.Once);
    }

    [Fact]
    public async Task UpdateTodoItemAsync_CallsRepositoryMethod()
    {
        // Arrange
        var updatedItem = new TodoItem { TodoItemId = 1, Title = "Task 1", Description = "Description 1" };

        // Acts
        await _service.UpdateTodoItemAsync(updatedItem);

        // Assert
        _mockItemRepository.Verify(repo => repo.UpdateTodoItemAsync(updatedItem), Times.Once);
    }

    [Fact]
    public async Task DeleteTodoItemAsync_CallsRepositoryMethod()
    {
        // Arrange
        var itemToDelete = 1;

        // Acts
        await _service.DeleteTodoItemAsync(itemToDelete);

        // Assert
        _mockItemRepository.Verify(repo => repo.DeleteTodoItemAsync(itemToDelete), Times.Once);
    }

    [Fact]
    public async Task GetTodoItemByIdAsync_ReturnsItem()
    {
        // Arrange
        var expectedItem = new TodoItem { TodoItemId = 1, Title = "Task 1", Description = "Description 1" };
        var clonedItem = JsonSerializer.Deserialize<TodoItem>(JsonSerializer.Serialize(expectedItem));

        _mockItemRepository
            .Setup(repo => repo.GetTodoItemByIdAsync(1))
            .ReturnsAsync(clonedItem);

        // Acts
        var result = await _service.GetTodoItemByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedItem.TodoItemId, result.TodoItemId);
    }
}
