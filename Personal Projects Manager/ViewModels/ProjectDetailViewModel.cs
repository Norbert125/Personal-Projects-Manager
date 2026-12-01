using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Models;
using Personal_Projects_Manager.Services;
using System.Collections.ObjectModel;

namespace Personal_Projects_Manager.ViewModels {
    public partial class ProjectDetailViewModel : ViewModelBase, IQueryAttributable {

        private IProjectRepository repository;

        private Project? project;

        private string key = "";

        private StepGroup? draggedGroup;

        private Todo? draggedTodo;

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
            if (total == 0) { this.ProgressText = "No steps yet"; } else { this.ProgressText = $"{done}/{total} · {(int)Math.Round(this.ProgressValue * 100)}%"; }
        }

        private async Task SaveAndRefreshAsync() {
            if (project == null) return;
            var p = project;
            bool saved = await RunSafeAsync(() => repository.SaveProjectAsync(p), Load);
            if (saved) UpdateProgress();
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
                Description = loaded.Description ?? "";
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
                foreach (Step step in loaded.Steps) {
                    Steps.Add(new StepGroup(step));
                }
                HasSteps = Steps.Count > 0;
                UpdateProgress();
            } finally { IsBusy = false; }
        }


        [RelayCommand]
        private async Task AddStep() {
            await Shell.Current.GoToAsync("stepedit?projectKey=" + key);
        }

        [RelayCommand]
        private async Task EditStep(StepGroup group) {
            await Shell.Current.GoToAsync("stepedit?projectKey=" + key + "&stepKey=" + group.Step.Key);
        }

        [RelayCommand]
        private async Task EditTodo(Todo todo) {
            await Shell.Current.GoToAsync("todoedit?projectKey=" + key + "&todoKey=" + todo.Key);
        }

        [RelayCommand]
        private async Task EditProject(){
            await Shell.Current.GoToAsync("projectedit?key=" + key);
        }

        [RelayCommand]
        private async Task ToggleTodo(Todo todo) {
            todo.IsDone = !todo.IsDone;
            todo.CompletedAt = todo.IsDone ? DateTime.UtcNow : null;
            StepGroup? group = Steps.FirstOrDefault(g => g.Contains(todo));
            group?.Refresh();
            await SaveAndRefreshAsync();
        }

        [RelayCommand]
        private async Task AddTodo(StepGroup group) {
            string title = group.NewTodoTitle.Trim();
            if (title == "" || group.NewTodoError != "") return;
            Todo todo = new Todo { Key = repository.NewTodoKey(group.Step), Title = title, Position = group.Step.Todos.Count + 1 };
            group.Step.Todos.Add(todo);
            group.Add(todo);
            group.NewTodoTitle = "";
            group.Refresh();
            await SaveAndRefreshAsync();
        }

        [RelayCommand]
        private async Task DeleteTodo(Todo todo) {
            StepGroup? group = Steps.FirstOrDefault(g => g.Contains(todo));
            if (group == null) return;
            group.Step.Todos.Remove(todo);
            group.Remove(todo);
            int position = 1;
            foreach(Todo t in group.Step.Todos) {
                t.Position = position; position++;
            }
            group.Refresh();
            await SaveAndRefreshAsync();
        }

        [RelayCommand]
        private async Task ToggleStepDone(StepGroup group) {
            if (group.Step.Todos.Count > 0) return;
            group.Step.IsDone = !group.Step.IsDone;
            group.Refresh();
            await SaveAndRefreshAsync();
        }

        [RelayCommand]
        private async Task DeleteStep(StepGroup group) {
            if (project == null){ return; }
            var p = project;
            bool confirmed = await Shell.Current.DisplayAlertAsync("Delete step?", 
                                                                   $"{group.Step.Name} and its {group.Step.Todos.Count} todos will be deleted.", "Delete", "Cancel");
            if (!confirmed) { return; }
            p.Steps.Remove(group.Step);
            Steps.Remove(group);
            int position = 1;
            foreach(Step s in p.Steps) {
                s.Position = position;
                position++;
            }
            HasSteps = Steps.Count > 0;
            await SaveAndRefreshAsync();
        }

        [RelayCommand]
        private async Task DeleteProject() {

            if (project == null) { return; }
            var p = project;
            bool goOn = await Shell.Current.DisplayAlertAsync("Delete project?", $"{p.Name} and all its steps and todos will be permanently deleted.", "Continue", "Cancel");
            if (!goOn) { return; }
            string? answer = await Shell.Current.DisplayPromptAsync("Confirm delete", "Type: Delete " + p.Name, "Delete", "Cancel" );
            if (answer  == null) { return; }
            if (answer.Trim() != "Delete " + p.Name) {
                await Shell.Current.DisplayAlertAsync("Not deleted", "Name didn't match, nothing deleted.", "OK");
                return;
            }
            bool deleted = await RunSafeAsync(() => repository.DeleteProjectAsync(p.Key), () => Task.CompletedTask);
            if (deleted) { await Shell.Current.GoToAsync(".."); }

        }

        [RelayCommand]
        private void StepDragStarted(StepGroup group) {
            draggedGroup = group;
            group.IsDraging = true;
            draggedTodo = null;
        }
        [RelayCommand]
        private void TodoDragStarted(Todo todo) {
            draggedTodo = todo; 
            todo.IsDraging = true;
            draggedGroup = null;
        }

        [RelayCommand]
        private async Task StepDropped(StepGroup target) {
            ClearDragState();

            var dragged = draggedGroup;

            draggedGroup = null;

            if (dragged == null || dragged == target || project == null) {return;}

            int from = Steps.IndexOf(dragged);
            int to = Steps.IndexOf(target);

            Steps.Move(from, to);

            var step = project.Steps[from];
            project.Steps.RemoveAt(from);
            project.Steps.Insert(to, step);

            int position = 1;
            foreach(Step s in project.Steps) {
                s.Position = position++;
            }

            await SaveAndRefreshAsync();
        }


        private async Task MoveTodoAsync(Todo todo, StepGroup targetGroup, Todo? before) {

            var sourceGroup = Steps.FirstOrDefault(g => g.Contains(todo));
            if (sourceGroup == null) { return; }

            sourceGroup.Remove(todo);
            sourceGroup.Step.Todos.Remove(todo);

            int index = before == null ? targetGroup.Count : targetGroup.IndexOf(before);

            targetGroup.Insert(index, todo);
            targetGroup.Step.Todos.Insert(index, todo);

            if (sourceGroup != targetGroup) {
                todo.Key = repository.NewTodoKey(targetGroup.Step);
            }

            int position = 1;
            foreach(Todo t in targetGroup.Step.Todos) {
                t.Position = position++;
            }

            if (sourceGroup != targetGroup) {
                int pos = 1;
                foreach (Todo t in sourceGroup.Step.Todos) {
                    t.Position = pos++;
                }
            }

            sourceGroup.Refresh();
            targetGroup.Refresh();

            await SaveAndRefreshAsync();

        }

        [RelayCommand]
        private async Task TodoDropped(Todo target) {
            ClearDragState();
            var dragged = draggedTodo;
            draggedTodo = null;
            if(dragged==null || dragged == target || project == null) { return; }

            var targetGroup = Steps.FirstOrDefault(g => g.Contains(target));
            if(targetGroup == null) { return; }
            await MoveTodoAsync(dragged, targetGroup, target);
        }

        [RelayCommand]
        private async Task TodoDroppedAtEnd(StepGroup group) {

            ClearDragState();
            var dragged = draggedTodo;
            draggedTodo = null;
            if(dragged == null || project == null) { return; }
            await MoveTodoAsync(dragged, group, null);

        }


        private void ClearDragState() {
            foreach (var group in Steps) {
                group.IsDraging = false;
                group.IsDropTarget = false;
                foreach(var todo in group) {
                    todo.IsDraging = false;
                    todo.IsDropTarget = false;
                }
            }
        }

        [RelayCommand]
        private void TodoDragOver(Todo target) {
            if (draggedTodo!=null&&draggedTodo!=target) { target.IsDropTarget = true; }
        }

        [RelayCommand]
        private void TodoDragLeave(Todo target) {
            target.IsDropTarget = false;
        }

        [RelayCommand]
        private void GroupDragOver(StepGroup group) {
            if (draggedTodo != null || (draggedGroup!= null && draggedGroup != group) ) { group.IsDropTarget = true; }
        }


        [RelayCommand]
        private void GroupDragLeave(StepGroup group) {
            group.IsDropTarget = false;
        }

        [RelayCommand]
        private void DragEnded() {
            ClearDragState();
            draggedGroup = null;
            draggedTodo = null;
        }


    }
}
