using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Personal_Projects_Manager.Services;
using System.Text.Json;
using Personal_Projects_Manager.Models;
using System.Linq.Expressions;
namespace Personal_Projects_Manager.ViewModels;

public partial class SettingsViewModel : ViewModelBase {

    private SettingsService settings;

    private IProjectRepository repository;

    public List<string> ThemeOptions { get; } = new List<string> {"System","Light","Dark"};
    public List<string> SortOptions { get; } = new List<string> {"Priority", "Due date", "Name" };
    public List<string> StatusFilterOptions { get; } = new List<string> {"All", "Idea", "Active", "Paused", "Done" };
    public List<string> DateFormatOptions { get; } = new List<string> { "Device default", "Nov 24, 2026", "24.11.2026","2026-11-24" };

    [ObservableProperty]
    private string selectedDateFormat = "";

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
        selectedDateFormat = settings.DateFormat;
    }

    partial void OnSelectedDateFormatChanged(string value) { settings.DateFormat = value; DateDisplay.DateFormat = value; }

    partial void OnSelectedThemeChanged(string value) { settings.Theme = value; settings.ApplyTheme(); }

    partial void OnSelectedDefaultSortChanged(string value) => settings.DefaultSort = value;

    partial void OnSelectedDefaultFilterChanged(string value) => settings.DefaultStatusFilter = value;

    partial void OnRemindersEnabledChanged(bool value) => settings.RemindersEnabled = value;


    [RelayCommand]
    private async Task Export() {
        var projects = await repository.GetProjectsAsync();
        var json = JsonSerializer.Serialize(projects, new JsonSerializerOptions { WriteIndented = true } );
        var filename = "projects-export-" + DateTime.Today.ToString("yyyy-MM-dd") + ".json";
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var path = Path.Combine(folder, filename);

        try {
            await File.WriteAllTextAsync(path, json);
            await Shell.Current.DisplayAlertAsync("Exported", path ,"OK");
        } catch (Exception ex) { await Shell.Current.DisplayAlertAsync("Not exported", ex.Message, "OK"); }

    }

    [RelayCommand]
    private async Task DeleteAll() {
        var projects = await repository.GetProjectsAsync();
        if (projects.Count == 0) { await Shell.Current.DisplayAlertAsync("Nothing to delete", "There are no projects yet.", "OK"); return; }
        bool choice = await Shell.Current.DisplayAlertAsync("Delete all data?", "All " 
            + projects.Count + " projects, with their steps and todos, will be deleted. This can't be undone.", "Continue", "Cancel");
        if (!choice) { return; }

        string? answer = await Shell.Current.DisplayPromptAsync("Confirm delete", "Type: Delete all data", "Delete", "Cancel");
        if (answer == null) { return; }
        if (answer.Trim() != "Delete all data") {
            await Shell.Current.DisplayAlertAsync("Not deleted", "Text didn't match, nothing deleted.", "OK");
            return;
        }

        try {
            await repository.DeleteAllAsync();
        } catch (Exception ex) {
            await Shell.Current.DisplayAlertAsync("Couldn't delete", ex.Message , "OK"); return;
        }
        await Shell.Current.DisplayAlertAsync("All data deleted", "You're starting fresh.", "OK");
    }

    [RelayCommand]
    private async Task Import() {
        var options = new PickOptions { PickerTitle = "Pick a backup",
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>> { { DevicePlatform.WinUI, new[] { ".json" } } }) };
        var file = await FilePicker.Default.PickAsync(options);
        if (file == null) { return; }
        using var stream = await file.OpenReadAsync();
        using var reader = new StreamReader(stream);
        string text = await reader.ReadToEndAsync();

        List<Project>? list;

        try {
            list = JsonSerializer.Deserialize<List<Project>>(text); 
        } catch (JsonException ) { await Shell.Current.DisplayAlertAsync("Not a backup", "That file isn't a backup from this app.", "OK"); return; }

        if (list == null || list.Count == 0 || list.Any(p => string.IsNullOrEmpty(p.Key)
            || string.IsNullOrEmpty(p.Name)) || list.Select(p => p.Key).Distinct().Count() != list.Count() ) {
            await Shell.Current.DisplayAlertAsync("Not a backup", "That file isn't a backup from this app.", "OK"); return;
        }
        var current = await repository.GetProjectsAsync();
        bool ok = await Shell.Current.DisplayAlertAsync("Replace all data?",
            "Your " + current.Count + " projects will be replaced by the " + list.Count + " in the backup. This can't be undone.", "Replace", "Cancel");
        if (!ok) { return; }

        try {
            await repository.ReplaceAllAsync(list);
        } catch (Exception ex) {
            await Shell.Current.DisplayAlertAsync("Import failed", ex.Message, "OK"); return;
        }
        await Shell.Current.DisplayAlertAsync("Imported", list.Count + " projects restored.", "OK");

    }

}
