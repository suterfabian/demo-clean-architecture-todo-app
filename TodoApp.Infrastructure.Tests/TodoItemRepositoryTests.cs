using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Enums;
using TodoApp.Infrastructure.Data;
using TodoApp.Infrastructure.Repositories;
using Xunit;

namespace TodoApp.Infrastructure.Tests;
public class TodoItemRepositoryTests : IAsyncLifetime
{
    private AppDbContext _appDbContext = null!;
    private TodoItemRepository _repository = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // isolierte DB
            .Options;

        _appDbContext = new AppDbContext(options);
        _repository = new TodoItemRepository(_appDbContext);

        // Optional: Seed-Daten, falls du sie brauchst
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await _appDbContext.Database.EnsureDeletedAsync(); // saubere Bereinigung
        await _appDbContext.DisposeAsync();
    }

    [Fact]
    public async Task AddItemAddTodoItemAsync_ShouldAddItem()
    {
        // Arrange
        var newItem = new TodoItem
        {
            TodoItemId = 1,
            TodoListId = 1,
            Title = "Task 1",
            Description = "Description 1",
            DueDate = DateTime.Now,
            IsCompleted = false,
            Priority = PriorityLevel.Low,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };

        // Act
        await _repository.AddTodoItemAsync(newItem);
        var resultItem = await _repository.GetTodoItemByIdAsync(1);

        // Assert
        Assert.NotNull(resultItem);
        Assert.Equal("Task 1", resultItem.Title);
    }

    [Fact]
    public async Task GetAllItemsAsync_ShouldGetAllItems()
    {
        // Arrange
        _appDbContext.AddRange(
            new TodoItem
            {
                TodoItemId = 1,
                TodoListId = 1,
                Title = "Task 1",
                Description = "Description 1",
                DueDate = DateTime.Now,
                IsCompleted = false,
                Priority = PriorityLevel.Low,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            },
            new TodoItem
            {
                TodoItemId = 2,
                TodoListId = 1,
                Title = "Task 2",
                Description = "Description 2",
                DueDate = DateTime.Now,
                IsCompleted = false,
                Priority = PriorityLevel.Low,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            });
        _appDbContext.SaveChanges();

        // Act
        var items = await _repository.GetAllItemsAsync();

        // Assert
        Assert.NotNull(items);
        Assert.Equal(2, items.Count());
    }

    [Fact]
    public async Task GetTodoItemByIdAsync_ShouldReturnAnItem()
    {
        // Arrange
        await _appDbContext.AddAsync(
            new TodoItem
            {
                TodoItemId = 1,
                TodoListId = 1,
                Title = "Task 1",
                Description = "Description 1",
                DueDate = DateTime.Now,
                IsCompleted = false,
                Priority = PriorityLevel.Low,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            }
        );
        _appDbContext.SaveChanges();

        // Act
        var resultItem = await _repository.GetTodoItemByIdAsync(1);

        // Assert
        Assert.NotNull(resultItem);
        Assert.Equal("Task 1", resultItem.Title);
    }

    [Fact]
    public async Task GetTodoItemByIdAsync_ShouldNotReturnAnItem_ForInvalidId()
    {
        // Arrange
        await _appDbContext.AddAsync(
            new TodoItem
            {
                TodoItemId = 12,
                TodoListId = 1,
                Title = "Task 12",
                Description = "Description 12",
                DueDate = DateTime.Now,
                IsCompleted = false,
                Priority = PriorityLevel.Low,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            }
        );
        _appDbContext.SaveChanges();

        // Act
        var resultItem = await _repository.GetTodoItemByIdAsync(1);

        // Assert
        Assert.Null(resultItem);
    }

    [Fact]
    public async Task UpdateTodoItemAsync_ShouldUpdateAnItem()
    {
        // Arrange
        var item = new TodoItem
        {
            TodoItemId = 1,
            TodoListId = 1,
            Title = "Task 1",
            Description = "Description 1",
            DueDate = DateTime.Now,
            IsCompleted = false,
            Priority = PriorityLevel.Low,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };

        await _appDbContext.AddAsync(item);
        await _appDbContext.SaveChangesAsync();

        // Act – update the tracked entity directly
        item.Title = "Task 12";
        item.UpdatedAt = DateTime.Now;
        await _repository.UpdateTodoItemAsync(item);

        var resultItem = await _repository.GetTodoItemByIdAsync(1);

        // Assert
        Assert.NotNull(resultItem);
        Assert.Equal("Task 12", resultItem!.Title);
    }

    [Fact]
    public async Task DeleteTodoItemAsync_ShouldDeleteAnItem()
    {
        // Arrange
        var item = new TodoItem
        {
            TodoItemId = 1,
            TodoListId = 1,
            Title = "Task 1",
            Description = "Description 1",
            DueDate = DateTime.Now,
            IsCompleted = false,
            Priority = PriorityLevel.Low,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
        };
        await _appDbContext.AddAsync(item);
        await _appDbContext.SaveChangesAsync();

        // Act
        var itemBeforeDelete = await _repository.GetTodoItemByIdAsync(1);
        await _repository.DeleteTodoItemAsync(1);
        var itemAfterDelete = await _repository.GetTodoItemByIdAsync(1);

        // Assert
        Assert.NotNull(itemBeforeDelete);
        Assert.Null(itemAfterDelete);
    }
}
