using Personal_Projects_Manager.Services;

namespace Personal_Projects_Manager
{
    public partial class App : Application
    {
        public App(SettingsService settingsService)
        {
            InitializeComponent();
            settingsService.ApplyTheme();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}