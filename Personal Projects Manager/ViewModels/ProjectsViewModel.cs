using CommunityToolkit.Mvvm.ComponentModel;
using Personal_Projects_Manager.Services;
using Personal_Projects_Manager.Models;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
namespace Personal_Projects_Manager.ViewModels;

public partial class ProjectsViewModel : ViewModelBase {

    private IProjectRepository repository;
    private SettingsService settings;

    public ObservableCollection<ProjectCardViewModel> Projects { get; } = new();

    [ObservableProperty]
    private bool isEmpty;

    public List<string> StatusFilterOptions { get; } = new() { "All", "Idea", "Active", "Paused", "Done" };


    [ObservableProperty]
    private string  selectedStatusFilter = "";

    public List<string> SortOptions { get; } = new() {"Priority", "Due date" , "Name" };

    [ObservableProperty]
    private string selectedSort = "";

    public ProjectsViewModel(IProjectRepository repo, SettingsService setting) {
        this.repository = repo;
        this.settings = setting;

        this.selectedStatusFilter = settings.DefaultStatusFilter;
        this.selectedSort = settings.DefaultSort;
    }


    [RelayCommand]
    private async Task AddProject() {
        await Shell.Current.GoToAsync("projectedit");
    }

    [RelayCommand]
    private async Task OpenProject(ProjectCardViewModel card) {
        await Shell.Current.GoToAsync("projectdetail?key="+card.Key);
    }


    partial void OnSelectedSortChanged(string value) => LoadCommand.Execute(null);
    partial void OnSelectedStatusFilterChanged(string value) => LoadCommand.Execute(null);


    [RelayCommand]
    private async Task Load() {
        IsBusy = true;
        try {
            List<Project> list = new();

            await RunSafeAsync(async () => list = await repository.GetProjectsAsync(), () => Task.CompletedTask);

            if(SelectedStatusFilter != "All") { list = list.Where(p => p.Status.ToString() == SelectedStatusFilter).ToList(); }

            if (SelectedSort == "Priority") { list = list.OrderByDescending(p => p.Priority).ThenBy(p => p.Name).ToList(); }
            else if (SelectedSort == "Due date") { list = list.OrderBy(p => p.DueDate == null).ThenBy(p => p.DueDate).ThenBy(p => p.Name).ToList(); }
            else if (SelectedSort == "Name") { list = list.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToList(); }

            Projects.Clear();
            foreach(Project p in list) {
                Projects.Add(new ProjectCardViewModel(p));
            }
            IsEmpty = Projects.Count == 0;

        } finally { IsBusy = false; }

    }



}
