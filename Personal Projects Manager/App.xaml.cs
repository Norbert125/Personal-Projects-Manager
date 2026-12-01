using Personal_Projects_Manager.Models;
using Personal_Projects_Manager.Services;
using Personal_Projects_Manager.Views;

namespace Personal_Projects_Manager
{
    public partial class App : Application{

        private ReminderChecker reminderChecker;

        public App(SettingsService settingsService, ReminderChecker reminderChecker){
            this.reminderChecker = reminderChecker;
            InitializeComponent();
            settingsService.ApplyTheme();
            DateDisplay.DateFormat = settingsService.DateFormat;
        }

        protected override Window CreateWindow(IActivationState? activationState){

            var window = new Window(new SplashPage());
            window.Created += (s, e) => _ = reminderChecker.CheckAsync();
            window.Resumed += (s, e) => _ = reminderChecker.CheckAsync();
            window.Activated += (s, e) => _ = reminderChecker.CheckAsync();
            return window;
        }
    }
}