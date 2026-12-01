using System.Diagnostics;
using Personal_Projects_Manager.Models;

namespace Personal_Projects_Manager.Services;

public class ReminderChecker {

    private IProjectRepository repository;

    private NotificationService notifications;

    private SettingsService settings;

    private bool isRunning;


    public ReminderChecker(IProjectRepository repository, NotificationService notifications, SettingsService settings) {
        this.settings = settings;
        this.repository = repository;
        this.notifications = notifications;
    }

    private ReminderStage StageFor(int days) {

        return days switch {
            > 7 => ReminderStage.None,
            >= 2 => ReminderStage.WeekBefore,
            >= 0 => ReminderStage.DayBefore,
            _ => ReminderStage.Overdue
        };
        
    }


    private string TitleFor(ReminderStage stage, int days, string name) {

        if (stage == ReminderStage.WeekBefore) { return "Due in " + days + " days: " + name; }
        if (stage == ReminderStage.DayBefore && days==1) { return "Due tomorrow: " + name; }
        if (stage == ReminderStage.DayBefore ) { return "Due today: " + name;  }
        if (stage == ReminderStage.Overdue) { return "Overdue: " + name; }

        return "";

    }


    public async Task CheckAsync() {
        if (isRunning) { return; }
        if (!settings.RemindersEnabled) { return; }
        isRunning = true;

        try {

            notifications.Initialize();
            if (! await notifications.RequestPermissionAsync()) { return; }
            var projects = await repository.GetProjectsAsync();
            foreach (var p in projects) {
                if (p.Status == ProjectStatus.Done) { continue; }
                bool changed = false;
                if (p.DueDate != null) {

                    int days = DateDisplay.DaysFromToday(p.DueDate.Value);
                    var stage = StageFor(days);
                    if(stage > p.DueStage) {
                        notifications.Show(p.Key.GetHashCode(), TitleFor(stage, days, p.Name), p.Name);
                        p.DueStage = stage;
                        changed = true;
                    }
                }
                foreach (var step in p.Steps) {
                    
                    if (!Progress.IsStepComplete(step) && step.Deadline!=null) {
                        int days = DateDisplay.DaysFromToday(step.Deadline.Date);
                        var stage = StageFor(days);
                        if (stage > step.Deadline.Stage) {
                            notifications.Show(step.Key.GetHashCode(), TitleFor(stage, days, step.Name), p.Name + " > " + step.Name);
                            step.Deadline = step.Deadline with { Stage = stage };
                            changed = true;
                        }
                    }

                    foreach (var todo in step.Todos) {
                        
                        if (todo.IsDone || todo.Deadline==null) { continue; }
                        var days = DateDisplay.DaysFromToday(todo.Deadline.Date);
                        var stage = StageFor(days);
                        if (stage > todo.Deadline.Stage) {
                            notifications.Show(todo.Key.GetHashCode(), TitleFor(stage,days,todo.Title), p.Name + " > " + step.Name );
                            todo.Deadline = todo.Deadline with { Stage = stage };
                            changed = true;
                        }
                    }
                }

                if (changed) {
                    await repository.SaveProjectAsync(p);
                }
            }

        } catch (Exception ex) {
            Debug.WriteLine(ex);
        } finally {
            isRunning = false;
        }

        
    }


}
