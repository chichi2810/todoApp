using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDo2.Models;

public class TodoItem : INotifyPropertyChanged
{
    public Guid Id { get; } = Guid.NewGuid();

    string _title = string.Empty;
    public string Title
    {
        get => _title;
        set { if (_title != value) { _title = value; OnPropertyChanged(); } }
    }

    string _details = string.Empty;
    public string Details
    {
        get => _details;
        set { if (_details != value) { _details = value; OnPropertyChanged(); } }
    }

    DateTimeOffset _createdAt = DateTimeOffset.Now;
    public DateTimeOffset CreatedAt
    {
        get => _createdAt;
        set { if (_createdAt != value) { _createdAt = value; OnPropertyChanged(); } }
    }

    DateTimeOffset? _completedAt;
    public DateTimeOffset? CompletedAt
    {
        get => _completedAt;
        set
        {
            if (_completedAt == value)
                return;

            _completedAt = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsCompleted));
            OnPropertyChanged(nameof(CheckboxIcon));
        }
    }

    DateTimeOffset? _deadline;
    public DateTimeOffset? Deadline
    {
        get => _deadline;
        set
        {
            if (_deadline == value)
                return;
            _deadline = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasDeadline));
            OnPropertyChanged(nameof(DeadlineText));
        }
    }

    public bool HasDeadline => Deadline.HasValue;

    // Used in the XAML "deadline badge" label.
    public string DeadlineText =>
        Deadline.HasValue ? Deadline.Value.ToString("MMM d, yyyy") : string.Empty;

    public bool IsCompleted => CompletedAt.HasValue;

    // Simple ASCII icons (to avoid font/emoji issues across platforms).
    public string CheckboxIcon => IsCompleted ? "X" : "O";

    public event PropertyChangedEventHandler? PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
