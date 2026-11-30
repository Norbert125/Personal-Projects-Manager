using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Services;

namespace Personal_Projects_Manager.ViewModels;

public partial class SettingsViewModel : ViewModelBase {

    private SettingsService settings;

    private IProjectRepository repository;

    public List<string> ThemeOptions { get; } = new List<string> {"System","Light","Dark"};
    public List<string> SortOptions { get; } = new List<string> {"Priority", "Due date", "Name" };
    public List<string> StatusFilterOptions { get; } = new List<string> {"All", "Idea", "Active", "Paused", "Done" };

    [ObservableProperty]
    private string selectedTheme;

    [ObservableProperty]
    private string selectedDefaultSort;

    [ObservableProperty]
    private string selectedDefaultFilter;

    [ObservableProperty]
    private bool remindersEnabled;

    public SettingsViewModel(SettingsService settingsService, IProjectRepository repository) {
        this.settings = settingsService;
        this.repository = repository;
        selectedTheme = settings.Theme;
        selectedDefaultSort = settings.DefaultSort;
        selectedDefaultFilter = settings.DefaultStatusFilter;
        remindersEnabled = settings.RemindersEnabled;
    }


    partial void OnSelectedThemeChanged(string value) { settings.Theme = value; settings.ApplyTheme(); }

    partial void OnSelectedDefaultSortChanged(string value) => settings.DefaultSort = value;

    partial void OnSelectedDefaultFilterChanged(string value) => settings.DefaultStatusFilter = value;

    partial void OnRemindersEnabledChanged(bool value) => settings.RemindersEnabled = value;


    [RelayCommand]
    private async Task Export() {

    }


}
