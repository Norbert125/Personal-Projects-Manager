
using Personal_Projects_Manager.Models;

namespace Personal_Projects_Manager.ViewModels;

public class ProjectCardViewModel  {

    public string Key { get; } = "";

    public string Name { get; } = "";

    public ProjectStatus Status { get; }

    public string StatusText { get; } = "";

    public string PriorityText { get; } = "";

    public bool HasDueDate { get; }

    public string DueText { get; } = "";

    public bool IsOverdue { get; }

    public double ProgressValue { get; }

    public string ProgressText { get; } = "";


    public ProjectCardViewModel(Project prod) {
        this.Key = prod.Key;
        this.Name = prod.Name;
        this.Status = prod.Status;

        this.StatusText = prod.Status.ToString();
        this.PriorityText = prod.Priority.ToString();

        this.HasDueDate = prod.DueDate != null;
        if (prod.DueDate!=null) {
            this.DueText = DateDisplay.DueText(prod.DueDate.Value);
            this.IsOverdue = DateDisplay.IsOverdue(prod.DueDate.Value) && prod.Status != ProjectStatus.Done; 
        }

        var (done, total) = Progress.ForProject(prod);
        this.ProgressValue = Progress.Fraction(done, total);
        if (total == 0) { this.ProgressText = "No steps yet"; }
        else { this.ProgressText = $"{done}/{total} · {(int)Math.Round(this.ProgressValue*100)}%"; }


    }

}
