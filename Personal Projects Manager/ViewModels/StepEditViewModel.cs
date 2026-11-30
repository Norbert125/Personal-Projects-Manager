using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Models;
using Personal_Projects_Manager.Services;

namespace Personal_Projects_Manager.ViewModels;

public partial class StepEditViewModel : ViewModelBase, IQueryAttributable {


    private IProjectRepository repository;

    private Project? project;

    private Step? step;

    [ObservableProperty]
    private string pageTitle = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string name = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string notes = "";

    [ObservableProperty]
    private bool hasDueDate = false;

    [ObservableProperty]
    private DateTime dueDate;

    [ObservableProperty]
    private string nameError = "";

    [ObservableProperty]
    private string notesError = "";

    public bool CanSave { get => NameError == "" && NotesError == ""; }


    private void Validate() {
        string trimmedName = Name.Trim();
        if (trimmedName == "") { NameError = "Name is required"; } 
        else if (trimmedName.Length > 100) { NameError = "Max 100 characters"; } 
        else { NameError = ""; }
        NotesError = Notes.Trim().Length > 500 ? "Max 500 characters" : "";
    }

    partial void OnNameChanged(string value) => Validate();
    partial void OnNotesChanged(string value) => Validate();


    public StepEditViewModel(IProjectRepository repository) {
        this.repository = repository;
    }


    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task Save() {

        Validate();
        if (!CanSave) { return; }
        string trimmedName = Name.Trim();
        string trimmedNotes = Notes.Trim();
        if (project == null) { return; }
        var p = project;
        if (step == null) { step = new Step { Key = repository.NewStepKey(p), Position = p.Steps.Count + 1 }; p.Steps.Add(step); }
        var s = step;
        if (!HasDueDate) { s.Deadline = null; } else {
            DateTime newDate = DateDisplay.ToStorage(DueDate);
            if (s.Deadline == null || s.Deadline.Date != newDate) { s.Deadline = new Deadline { Date = newDate, Stage = ReminderStage.None }; }
        }
        s.Name = trimmedName;
        s.Notes = trimmedNotes == "" ? null : trimmedNotes;
        bool saved = await RunSafeAsync(() => repository.SaveProjectAsync(p), () => Task.CompletedTask);
        if (saved) { await Shell.Current.GoToAsync(".."); }

    }

    [RelayCommand]
    private async Task Cancel() {
        await Shell.Current.GoToAsync("..");
    }

    private async Task LoadAsync(string projectKey, string stepKey) {

        Project? loaded = null;
        bool ok = await RunSafeAsync(async () => loaded = await repository.GetProjectAsync(projectKey), () => Shell.Current.GoToAsync(".."));
        if (!ok) { return; }
        if (loaded == null) { await Shell.Current.GoToAsync("..");  return; }
        project = loaded;
        if (stepKey == "") { step = null; PageTitle = "New step"; Name = ""; Notes = ""; HasDueDate = false; DueDate = DateTime.Today; Validate(); return; }
        Step? found = loaded.Steps.FirstOrDefault(s => s.Key == stepKey);
        if (found == null) { await Shell.Current.GoToAsync(".."); return; }
        step = found;
        PageTitle = "Edit step";
        Name = found.Name;
        Notes = found.Notes ?? "";
        HasDueDate = found.Deadline != null;
        DueDate = found.Deadline != null ? DateTime.SpecifyKind(found.Deadline.Date, DateTimeKind.Utc).ToLocalTime().Date : DateTime.Today;
        Validate();

    }

    public void ApplyQueryAttributes(IDictionary<string, object> query) {
        string projectKey = "";
        string stepKey = "";
        if (query.TryGetValue("projectKey", out var foundProject)) { projectKey = foundProject?.ToString() ?? ""; }
        if(query.TryGetValue("stepKey", out var foundStep)) { stepKey = foundStep?.ToString() ?? ""; }
        if(projectKey == "" ) { _ = Shell.Current.GoToAsync(".."); return; }
        _ = LoadAsync(projectKey, stepKey);

    }


}
