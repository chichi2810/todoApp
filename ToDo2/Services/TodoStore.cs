using System.Collections.ObjectModel;
using ToDo2.Models;

namespace ToDo2.Services;

public sealed class TodoStore
{
    public static TodoStore Instance { get; } = new();

    private TodoStore()
    {
    }

    public ObservableCollection<TodoItem> Pending { get; } = new();
    public ObservableCollection<TodoItem> Completed { get; } = new();

    public void Add(string title, string details, DateTimeOffset? deadline)
    {
        Pending.Insert(0, new TodoItem
        {
            Title = title.Trim(),
            Details = details.Trim(),
            CreatedAt = DateTimeOffset.Now,
            Deadline = deadline
        });
    }

    public void Update(TodoItem item, string title, string details, DateTimeOffset? deadline)
    {
        item.Title = title.Trim();
        item.Details = details.Trim();
        item.Deadline = deadline;
    }

    public void MarkComplete(TodoItem item)
    {
        if (!Pending.Contains(item))
            return;

        item.CompletedAt = DateTimeOffset.Now;
        Pending.Remove(item);
        Completed.Insert(0, item);
    }

    public void MarkIncomplete(TodoItem item)
    {
        if (!Completed.Contains(item))
            return;

        item.CompletedAt = null;
        Completed.Remove(item);
        Pending.Insert(0, item);
    }

    public void DeletePending(TodoItem item) => Pending.Remove(item);

    public void DeleteCompleted(TodoItem item) => Completed.Remove(item);
}
