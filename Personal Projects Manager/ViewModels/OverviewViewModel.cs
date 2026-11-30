using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Models;
using Personal_Projects_Manager.Services;
using System.Collections.ObjectModel;

namespace Personal_Projects_Manager.ViewModels;

public partial class OverviewViewModel : ViewModelBase {

    private IProjectRepository repository;

    [ObservableProperty]
    private int ideaCount;


    [ObservableProperty]
    private int activeCount;

    [ObservableProperty]
    private int pausedCount;


    [ObservableProperty]
    private int doneCount;


    [ObservableProperty]
    private int overdueCount;


    [ObservableProperty]
    private int doneThisWeek;


    [ObservableProperty]
    private int openTodoCount;


    [ObservableProperty]
    private string averageProgressText = "-";


    [ObservableProperty]
    private bool hasOverdue;

    public ObservableCollection<OverdueItemViewModel> Overdue { get; } = new();
    public ObservableCollection<ProjectCardViewModel> ActiveProjects { get; } = new();

    public OverviewViewModel(IProjectRepository repository) { this.repository = repository; }

    [RelayCommand]
    private async Task Load() {

        IsBusy = true;
        try {
            List<Project> projects = new();
            await RunSafeAsync(async () => projects = await repository.GetProjectsAsync(), () => Task.CompletedTask);
            var perStatus = projects.GroupBy(p => p.Status).ToDictionary(g=>g.Key,g=>g.Count());
            IdeaCount = perStatus.GetValueOrDefault(ProjectStatus.Idea);
            ActiveCount = perStatus.GetValueOrDefault(ProjectStatus.Active);
            PausedCount = perStatus.GetValueOrDefault(ProjectStatus.Paused);
            DoneCount = perStatus.GetValueOrDefault(ProjectStatus.Done);
            DateTime weekAgo = DateTime.UtcNow.AddDays(-7);
            DoneThisWeek = projects.SelectMany(p => p.Steps).SelectMany(s => s.Todos).Count(t => t.CompletedAt != null && t.CompletedAt > weekAgo);
            OpenTodoCount = projects.Where(p => p.Status != ProjectStatus.Done).Sum(p => p.Steps.Sum(s => s.Todos.Count(t => !t.IsDone)));
            var active = projects.Where(p => p.Status == ProjectStatus.Active).ToList();
            if(active.Count == 0) { AverageProgressText = "-"; }
            else {
                double avg = active.Average(p => Progress.Fraction(Progress.ForProject(p).Done, Progress.ForProject(p).Total));
                AverageProgressText = $"{(int)Math.Round(avg*100)}%";
            }
            List<OverdueItemViewModel> items = new();
            foreach (Project p in projects.Where(x => x.Status != ProjectStatus.Done)) {
                if (p.DueDate != null && DateDisplay.IsOverdue(p.DueDate.Value)) {
                    items.Add(new OverdueItemViewModel(p.Name, p.Name, p.Key, DateDisplay.DueText(p.DueDate.Value), "Project", p.DueDate.Value));
                }
                foreach (Step s in p.Steps) {
                    if (!Progress.IsStepComplete(s) && s.Deadline != null && DateDisplay.IsOverdue(s.Deadline.Date)) {
                        items.Add(new OverdueItemViewModel(s.Name, p.Name, p.Key, DateDisplay.DueText(s.Deadline.Date), "Step", s.Deadline.Date));
                    }
                    foreach(Todo t in s.Todos) {
                        if (!t.IsDone && t.Deadline != null && DateDisplay.IsOverdue(t.Deadline.Date)) {
                            items.Add(new OverdueItemViewModel(t.Title, p.Name, p.Key, DateDisplay.DueText(t.Deadline.Date), "Todo", t.Deadline.Date));
                        }
                    }
                }
            }
            Overdue.Clear();
            foreach(var item in items.OrderBy(i => i.SortDate)) {
                Overdue.Add(item);
            }
            OverdueCount = Overdue.Count;
            HasOverdue = OverdueCount > 0;
            ActiveProjects.Clear();
            foreach(Project a in active) {
                ActiveProjects.Add(new ProjectCardViewModel(a));
            }
        } finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task OpenProject(string key) {
        await Shell.Current.GoToAsync("projectdetail?key=" + key);
    }

}
