namespace TodoApp.Domain.Entities;

public class TodoList
{
    public int TodoListId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<TodoItem> Items { get; set; }
}
