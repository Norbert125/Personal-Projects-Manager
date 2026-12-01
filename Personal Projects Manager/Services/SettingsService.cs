namespace Personal_Projects_Manager.Services;

public class SettingsService {

    public string DateFormat { get => Preferences.Get("dateFormat", "Device default"); set => Preferences.Set("dateFormat", value); }

    public string Theme { get => Preferences.Get("theme", "Dark"); set => Preferences.Set("theme", value); }

    public string DefaultSort { get => Preferences.Get("defaultSort", "Priority") ; set => Preferences.Set("defaultSort",value); }

    public string DefaultStatusFilter { get => Preferences.Get("defaultFilter","All"); set => Preferences.Set("defaultFilter", value); }

    public bool RemindersEnabled { get => Preferences.Get("remindersEnabled", true); set => Preferences.Set("remindersEnabled",value); }


    public void ApplyTheme() {
        if (Theme == "Light") { Application.Current?.UserAppTheme = AppTheme.Light; }
        else if (Theme == "Dark" ) { Application.Current?.UserAppTheme = AppTheme.Dark; }
        else { Application.Current?.UserAppTheme = AppTheme.Unspecified; }
    }


}
