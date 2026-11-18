namespace Personal_Projects_Manager.ViewModels;

public class OverdueItemViewModel {

    public string Title { get; } = "";

    public string ProjectName { get; } = "";

    public string ProjectKey { get; } = "";

    public string DueText { get; } = "";

    public string KindText { get; } = "";

    public DateTime SortDate { get; }

    public OverdueItemViewModel(string title, string projectname, string projectKey, string duetext, string kindtext, DateTime sortDate) {
        this.Title = title;
        this.ProjectName = projectname;
        this.ProjectKey = projectKey;
        this.DueText = duetext;
        this.KindText = kindtext;
        this.SortDate = sortDate;
    }



}
