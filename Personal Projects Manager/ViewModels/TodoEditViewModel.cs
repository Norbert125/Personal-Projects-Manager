using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Models;
using Personal_Projects_Manager.Services;

namespace Personal_Projects_Manager.ViewModels;

public partial class TodoEditViewModel : ViewModelBase, IQueryAttributable {

    private IProjectRepository repository;
    private Project? project;
    private Todo? todo;

    [ObservableProperty]
    private string pageTitle = "";

    [ObservableProperty] 
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))] 
    private string title = "";
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))] 
    private string description = "";
    [ObservableProperty]
    private bool hasDueDate;
    [ObservableProperty]
    private DateTime dueDate;

    [ObservableProperty]
    private string titleError = "";

    [ObservableProperty]
    private string descriptionError = "";

    public bool CanSave { get => TitleError == "" && DescriptionError == ""; }


    private void Validate() {
        string trimmedTitle = Title.Trim();
        if (trimmedTitle == "") { TitleError = "Title is required"; } 
        else if (trimmedTitle.Length > 500) { TitleError = "Max 500 characters"; }
        else { TitleError = ""; }
        DescriptionError = Description.Trim().Length > 1000 ? "Max 1000 characters" : "";

    }

    partial void OnTitleChanged(string value) => Validate();
    partial void OnDescriptionChanged(string value) => Validate();

    private async Task LoadAsync(string projectKey, string todoKey)  {
        Project? loaded = null;
        bool ok = await RunSafeAsync(async () => loaded = await repository.GetProjectAsync(projectKey), () => Shell.Current.GoToAsync(".."));
        if (!ok) { return; }
        if (loaded == null) { await Shell.Current.GoToAsync(".."); return; }
        project = loaded;
        Todo? found = loaded.Steps.SelectMany(s => s.Todos).FirstOrDefault(t => t.Key == todoKey);
        if (found == null) { await Shell.Current.GoToAsync(".."); return; }
        todo = found;
        PageTitle = "Edit todo";
        Title = found.Title;
        Description = found.Description ?? "";
        HasDueDate = found.Deadline != null;
        DueDate = found.Deadline != null ? DateTime.SpecifyKind(found.Deadline.Date, DateTimeKind.Utc).ToLocalTime().Date : DateTime.Today;
        Validate();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query) {
        string projectKey = "";
        string todoKey = "";
        if (query.TryGetValue("projectKey", out var foundProject)) { projectKey = foundProject?.ToString() ?? ""; }
        if (query.TryGetValue("todoKey", out var foundTodo)) { todoKey = foundTodo?.ToString() ?? ""; }
        if (projectKey == "" || todoKey == "") { _ = Shell.Current.GoToAsync(".."); return; }
        _ = LoadAsync(projectKey, todoKey);
    }

    public TodoEditViewModel(IProjectRepository repository) { this.repository = repository; }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task Save() {
        Validate();
        if (!CanSave) { return; }
        string trimmedTitle = Title.Trim();
        string trimmedDescription = Description.Trim();
        if (project == null || todo == null) { return; }
        var p = project;
        var t = todo;
        if (!HasDueDate) { t.Deadline = null; } else {
            DateTime newDate = DateDisplay.ToStorage(DueDate);
            if (t.Deadline == null || t.Deadline.Date != newDate) { t.Deadline = new Deadline { Date = newDate, Stage = ReminderStage.None }; }
        }
        t.Title = trimmedTitle;
        t.Description = trimmedDescription == "" ? null : trimmedDescription;
        bool saved = await RunSafeAsync(() => repository.SaveProjectAsync(p), () => Task.CompletedTask);
        if (saved) { await Shell.Current.GoToAsync(".."); }
    }

    [RelayCommand]
    private async Task Cancel() {
        await Shell.Current.GoToAsync("..");
    }

}


