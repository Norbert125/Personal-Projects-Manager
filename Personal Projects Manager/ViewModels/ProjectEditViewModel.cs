using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Models;
using Personal_Projects_Manager.Services;

namespace Personal_Projects_Manager.ViewModels;

public partial class ProjectEditViewModel : ViewModelBase, IQueryAttributable {


    private IProjectRepository repository;

    private Project? project;

    [ObservableProperty]
    private string pageTitle = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string name = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string description = "";

    [ObservableProperty]
    private ProjectStatus selectedStatus;

    public List<ProjectStatus> StatusOptions { get; } = Enum.GetValues<ProjectStatus>().ToList();

    [ObservableProperty]
    private Priority selectedPriority;

    public List<Priority> PriorityOptions { get; } = Enum.GetValues<Priority>().ToList();

    [ObservableProperty]
    private bool hasDueDate = false;

    [ObservableProperty]
    private DateTime dueDate;

    [ObservableProperty]
    private string nameError = "";

    [ObservableProperty]
    private string descriptionError = "";

    public bool CanSave { get => NameError == "" && DescriptionError == ""; }

    private void Validate() {
        string trimmedName = Name.Trim();
        if(trimmedName == "") { NameError = "Name is required"; }
        else if (trimmedName.Length > 100) { NameError = "Max 100 characters"; }
        else { NameError = ""; }
        DescriptionError = Description.Trim().Length > 500 ? "Max 500 characters" : "";
    }

    partial void OnNameChanged(string value) => Validate();
    partial void OnDescriptionChanged(string value) => Validate();
    

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task Save() {

        Validate();
        if (!CanSave) { return; }
        string trimmedName = Name.Trim();
        string trimmedDescription = Description.Trim();
        if (project == null) { project = new Project { Key = repository.NewProjectKey(), CreatedAt = DateTime.UtcNow }; }
        var p = project;
        DateTime? newDue = HasDueDate ? DateDisplay.ToStorage(DueDate) : null;
        if(p.DueDate != newDue) { p.DueDate = newDue; p.DueStage = ReminderStage.None; }
        p.Name = trimmedName;
        p.Description = trimmedDescription == "" ? null : trimmedDescription;
        p.Status = SelectedStatus;
        p.Priority = SelectedPriority;
        bool saved = await RunSafeAsync(() => repository.SaveProjectAsync(p), () => Task.CompletedTask);
        if(saved) { await Shell.Current.GoToAsync(".."); }

    }

    [RelayCommand]
    private async Task Cancel() {
        await Shell.Current.GoToAsync("..");
    }



    public ProjectEditViewModel(IProjectRepository repository) {
        this.repository = repository;
    }


    private async Task LoadProjectAsync(string key) {
        Project? loaded = null;
        bool ok = await RunSafeAsync(async () => loaded = await repository.GetProjectAsync(key), () => Shell.Current.GoToAsync(".."));
        if (!ok) { return; }
        if (loaded == null) { await Shell.Current.GoToAsync(".."); return; }
        project = loaded;
        Name = loaded.Name;
        Description = loaded.Description ?? "";
        SelectedStatus = loaded.Status;
        SelectedPriority = loaded.Priority;
        HasDueDate = loaded.DueDate != null;
        DueDate = loaded.DueDate != null ? DateTime.SpecifyKind(loaded.DueDate.Value, DateTimeKind.Utc).ToLocalTime().Date : DateTime.Today;
        PageTitle = "Edit project";
        Validate();
    }


    public void ApplyQueryAttributes(IDictionary<string, object> query) {
        string key = "";
        if (query.TryGetValue("key", out var found)) { key = found?.ToString() ?? ""; }

        if (key != "") { _ = LoadProjectAsync(key); return; }

        project = null;
        PageTitle = "New project";
        Name = "";
        Description = "";
        SelectedStatus = ProjectStatus.Idea;
        SelectedPriority = Priority.Medium;
        HasDueDate = false;
        DueDate = DateTime.Today;
        Validate();

    }
}
