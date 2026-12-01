using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using Microsoft.UI.Windowing;
using Personal_Projects_Manager.Services;
using Personal_Projects_Manager.ViewModels;
using Personal_Projects_Manager.Views;

namespace Personal_Projects_Manager
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.Services.AddSingleton<IProjectRepository, Database>();
            builder.Services.AddSingleton<SettingsService>();
            builder.Services.AddSingleton<NotificationService>();
            builder.Services.AddSingleton<ReminderChecker>();
            builder.Services.AddTransient<ProjectsPage>();
            builder.Services.AddTransient<ProjectDetailPage>();
            builder.Services.AddTransient<ProjectEditPage>();
            builder.Services.AddTransient<StepEditPage>();
            builder.Services.AddTransient<TodoEditPage>();
            builder.Services.AddTransient<OverviewPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<ProjectsViewModel>();
            builder.Services.AddTransient<ProjectDetailViewModel>();
            builder.Services.AddTransient<ProjectEditViewModel>();
            builder.Services.AddTransient<StepEditViewModel>();
            builder.Services.AddTransient<TodoEditViewModel>();
            builder.Services.AddTransient<OverviewViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.ConfigureLifecycleEvents(events => 
            { events.AddWindows(windows =>
            windows.OnWindowCreated(window =>
            { if (window.AppWindow.Presenter is OverlappedPresenter presenter) { presenter.Maximize(); } } )  );   });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
