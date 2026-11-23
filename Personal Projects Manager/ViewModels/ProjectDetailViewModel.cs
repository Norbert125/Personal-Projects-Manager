using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Models;
using Personal_Projects_Manager.Services;
using System.Collections.ObjectModel;

namespace Personal_Projects_Manager.ViewModels {
    public partial class ProjectDetailViewModel : ViewModelBase , IQueryAttributable {

        private IProjectRepository repository;

        private Project? project;

        private string key = "";

        private StepGroup? dragged_group;

        [ObservableProperty]
        private string name = "";

        [ObservableProperty]
        private string description = "";

        [ObservableProperty]
        private bool hasDescription;

        [ObservableProperty]
        private ProjectStatus status;

        [ObservableProperty]
        private string statusText = "";

        [ObservableProperty]
        private string priorityText = "";

        [ObservableProperty]
        private bool hasDueDate;

        [ObservableProperty]
        private string dueText = "";

        [ObservableProperty]
        private bool isOverdue;

        [ObservableProperty]
        private double progressValue;

        [ObservableProperty]
        private string progressText = "";

        public ObservableCollection<StepGroup> Steps { get; } = new ObservableCollection<StepGroup>();

        [ObservableProperty]
        private bool hasSteps;


        public ProjectDetailViewModel(IProjectRepository repository) {
            this.repository = repository;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query) {
            if (query.TryGetValue("key", out var found)) {
            key = found?.ToString() ?? "";
            }
        }

        private void UpdateProgress() {
            if (project == null) return;
            var (done, total) = Progress.ForProject(project);
            ProgressValue = Progress.Fraction(done, total);
            if (total == 0) { this.ProgressText = "No steps yet"; }
            else { this.ProgressText = $"{done}/{total} · {(int)Math.Round(this.ProgressValue * 100)}%"; }
        }

        private async Task SaveAndRefreshAsync() {
            if (project == null) return;
            var p = project;
            bool saved = await RunSafeAsync(() => repository.SaveProjectAsync(p), Load);
            if (saved) UpdateProgress();
        }

        public async Task TodosReordered() {
            if (project == null) return;
            foreach(StepGroup group in Steps) {
                int position = 1;
                foreach(Todo todo in group) {
                    if(!todo.Key.StartsWith(group.Step.Key + "-", StringComparison.Ordinal)) {
                        todo.Key = repository.NewTodoKey(group.Step);}
                    todo.Position = position;
                    position++;
                }
            group.Step.Todos = group.ToList();
            group.Refresh();
            }
        await SaveAndRefreshAsync();
        }

        [RelayCommand]
        private async Task Load() {
            IsBusy = true;
            try {
                Project? loaded = null;
                await RunSafeAsync(async () => loaded = await repository.GetProjectAsync(key), () => Task.CompletedTask);
                if (loaded == null) {
                    await Shell.Current.GoToAsync(".."); return; 
                }
                project = loaded;
                Name = loaded.Name;
                Description = loaded.Description;
                HasDescription = !string.IsNullOrWhiteSpace(Description);
                Status = loaded.Status;
                StatusText = loaded.Status.ToString();
                PriorityText = loaded.Priority.ToString();
                HasDueDate = loaded.DueDate != null;
                if (loaded.DueDate != null) {
                    DueText = DateDisplay.DueText(loaded.DueDate.Value);
                    IsOverdue = DateDisplay.IsOverdue(loaded.DueDate.Value) && loaded.Status != ProjectStatus.Done;
                } else {
                    DueText = ""; IsOverdue = false;
                }
                Steps.Clear();
                foreach(Step step in loaded.Steps) {
                    Steps.Add(new StepGroup(step));
                }
                HasSteps = Steps.Count > 0;
                UpdateProgress();
            } finally { IsBusy = false; }
        }


    }
}
