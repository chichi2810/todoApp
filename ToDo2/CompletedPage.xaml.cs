using ToDo2.Models;
using ToDo2.Services;

namespace ToDo2;

public partial class CompletedPage : ContentPage
{
    readonly TodoStore _store = TodoStore.Instance;

    void UpdateEmptyState()
    {
        EmptyLabel.IsVisible = _store.Completed.Count == 0;
        CompletedCollection.IsVisible = !EmptyLabel.IsVisible;
    }

    public CompletedPage()
    {
        InitializeComponent();
        CompletedCollection.ItemsSource = _store.Completed;

        UpdateEmptyState();
        _store.Completed.CollectionChanged += (_, _) => UpdateEmptyState();
    }

    void OnMoveBackClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: TodoItem item })
            _store.MarkIncomplete(item);

        UpdateEmptyState();
    }

    async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: TodoItem item })
            return;

        if (!await DisplayAlertAsync("Delete task", $"Remove \"{item.Title}\" from completed?", "Delete", "Cancel"))
            return;

        _store.DeleteCompleted(item);

        UpdateEmptyState();
    }
}
