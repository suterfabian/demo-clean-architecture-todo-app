namespace TodoApp.Domain.Entities;

public class User
{
    public int UserId { get; set; }
    public string Usernme { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<TodoList> TodoLists { get; set; }
}
