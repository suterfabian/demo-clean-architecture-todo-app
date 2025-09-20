using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Entities;

public class TodoItem
{
    public int TodoItemId { get; set; }
    public int TodoListId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public PriorityLevel Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
