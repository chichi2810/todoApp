using ToDo2.Models;
using ToDo2.Services;

namespace ToDo2;

public partial class ToDoPage : ContentPage
{
    readonly TodoStore _store = TodoStore.Instance;

    TodoItem? _editingItem;

    public ToDoPage()
    {
        InitializeComponent();

        TasksCollection.ItemsSource = _store.Pending;
        _store.Pending.CollectionChanged += (_, _) => UpdateEmptyLabel();

        ClearInputs();
        ResetButtons();
        UpdateEmptyLabel();
    }

    void UpdateEmptyLabel()
    {
        var isEmpty = _store.Pending.Count == 0;
        EmptyLabel.IsVisible = isEmpty;
        TasksCollection.IsVisible = !isEmpty;
    }

    // MODAL CONTROL
    void OpenAddModal(object sender, EventArgs e)
    {
        _editingItem = null;
        ModalTitle.Text = "NEW TASK";
        ClearInputs();
        ResetButtons();
        ShowModal();
    }

    void EditTaskClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn)
            return;

        if (btn.BindingContext is not TodoItem item)
            return;

        StartEdit(item);
        ShowModal();
    }

    void ShowModal()
    {
        ModalBackdrop.IsVisible = true;
        ModalFrame.IsVisible = true;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            TitleEntry.Focus();
        });
    }

    void CloseModal(object sender, EventArgs e)
    {
        ModalBackdrop.IsVisible = false;
        ModalFrame.IsVisible = false;
        _editingItem = null;
        ClearInputs();
        ResetButtons();
    }


    // Add
    void AddToDoItem(object sender, EventArgs e)
    {
        var title = TitleEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(title))
            return;

        var details = DetailsEditor.Text?.Trim() ?? string.Empty;

        _store.Add(title, details, null);

        _editingItem = null;
        ClearInputs();
        ResetButtons();
        UpdateEmptyLabel();
        CloseModal(sender, e);
    }

    void StartEdit(TodoItem item)
    {
        _editingItem = item;
        ModalTitle.Text = "EDIT TASK";

        TitleEntry.Text = item.Title;
        DetailsEditor.Text = item.Details;


        AddBtn.IsVisible = false;
        EditBtn.IsVisible = true;
        CancelBtn.IsVisible = true;
    }

    // Save edit
    void EditToDoItem(object sender, EventArgs e)
    {
        if (_editingItem == null)
            return;

        var title = TitleEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(title))
            return;

        var details = DetailsEditor.Text?.Trim() ?? string.Empty;

        _store.Update(_editingItem, title, details, null);

        _editingItem = null;
        ClearInputs();
        ResetButtons();
        UpdateEmptyLabel();
        CloseModal(sender, e);
    }

    // Cancel edit
    void CancelEdit(object sender, EventArgs e)
    {
        _editingItem = null;
        ClearInputs();
        ResetButtons();
        UpdateEmptyLabel();
    }

    // Delete
    async void DeleteToDoItem(object sender, EventArgs e)
    {
        if (sender is not Button btn)
            return;

        if (btn.BindingContext is not TodoItem item)
            return;

        if (!await DisplayAlertAsync("Delete task", $"Remove \"{item.Title}\"?", "Delete", "Cancel"))
            return;

        _store.DeletePending(item);

        if (_editingItem == item)
            CancelEdit(sender, e);

        UpdateEmptyLabel();
    }

    // Complete
    void ToggleComplete(object sender, EventArgs e)
    {
        if (sender is not Button btn)
            return;

        if (btn.BindingContext is not TodoItem item)
            return;

        if (_editingItem == item)
            CancelEdit(sender, e);

        _store.MarkComplete(item);
        UpdateEmptyLabel();
    }

    // Helpers
    void ClearInputs()
    {
        TitleEntry.Text = string.Empty;
        DetailsEditor.Text = string.Empty;
    }

    void ResetButtons()
    {
        AddBtn.IsVisible = true;
        EditBtn.IsVisible = false;
        CancelBtn.IsVisible = false;
    }
}