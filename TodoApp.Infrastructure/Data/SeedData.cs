using TodoApp.Domain.Entities;
using TodoApp.Domain.Enums;

namespace TodoApp.Infrastructure.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Users.Any()) return;

        var now = DateTime.UtcNow;

        var users = CreateUsers(now);

        context.Users.AddRange(users);
        context.SaveChanges();
    }

    private static IEnumerable<User> CreateUsers(DateTime now)
    {
        var userInfos = new[]
        {
            new { Name = "Lena Lunte", Email = "lena.lunte@heaven.org" },
            new { Name = "Kaspar Knopf", Email = "kaspar.knopf@heaven.org" },
            new { Name = "Smirle Wankel", Email = "smirle.wankel@heaven.org" }
        };

        int userId = 1;
        int listId = 1;
        int itemId = 1;

        foreach (var info in userInfos)
        {
            var user = new User
            {
                UserId = userId++,
                Usernme = info.Name,
                Email = info.Email,
                CreatedAt = now,
                TodoLists = CreateTodoLists(info.Name, now, ref listId, ref itemId)
            };

            yield return user;
        }
    }

    private static List<TodoList> CreateTodoLists(
        string ownerName,
        DateTime now,
        ref int listId,
        ref int itemId)
    {
        var lists = new List<TodoList>();

        for (int i = 1; i <= 3; i++)
        {
            var list = new TodoList
            {
                TodoListId = listId++,
                Title = $"{ownerName}s Liste {i}",
                Description = $"Beschreibung für {ownerName}s Liste {i}",
                CreatedAt = now,
                UpdatedAt = now,
                Items = CreateTodoItems(i, now, ref itemId)
            };

            // FK wird automatisch gesetzt, wenn User.TodoLists gefüllt wird
            lists.Add(list);
        }

        return lists;
    }

    private static List<TodoItem> CreateTodoItems(
        int listNumber,
        DateTime now,
        ref int itemId)
    {
        var items = new List<TodoItem>();

        for (int i = 1; i <= 5; i++)
        {
            items.Add(new TodoItem
            {
                TodoItemId = itemId++,
                Title = $"Aufgabe {i} für Liste {listNumber}",
                Description = $"Beschreibung für Aufgabe {i} in Liste {listNumber}",
                DueDate = now.AddDays(i),
                IsCompleted = false,
                Priority = (PriorityLevel)(i % 3),
                CreatedAt = now,
                UpdatedAt = now
                // FK TodoListId wird automatisch gesetzt, wenn Liste.Items gefüllt wird
            });
        }

        return items;
    }
}
