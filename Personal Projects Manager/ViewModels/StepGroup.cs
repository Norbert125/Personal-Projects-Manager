using Personal_Projects_Manager.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
namespace Personal_Projects_Manager.ViewModels;

public class StepGroup  : ObservableCollection<Todo>{

    public Step Step { get; } 

    public string Name { get; private set; } = "";

    public string CountText { get; private set; } = "";

    public bool IsComplete { get; private set; }

    public bool IsEmpty { get; private set; }

    private string newTodoTitle = "";
    public string NewTodoError { get; private set; } = "";
    public string NewTodoTitle { get => newTodoTitle; set { 
            if (value == newTodoTitle) return; newTodoTitle = value;
            NewTodoError = value.Length > 500 ? "Max 500 characters" : "";
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.NewTodoTitle)));
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.NewTodoError)));
        } 
    }

    private bool isDraging;

    public bool IsDraging {
        get => isDraging; 
        set { if (value == isDraging) { return; } isDraging = value; OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsDraging))); }
    }

    private bool isDropTarget;

    public bool IsDropTarget {
        get => isDropTarget;
        set { if (value == isDropTarget) { return; } isDropTarget = value; OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsDropTarget))); }
    }

    public bool HasDueDate { get; private set; }

    public string DueText { get; private set; } = "";

    public bool IsOverdue { get; private set; }


    public void Refresh() {
        this.Name = this.Step.Name;
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.Name)));

        var (done, total) = Progress.ForStep(this.Step);
        this.CountText = $"{done}/{total}";
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.CountText)));

        this.IsComplete = Progress.IsStepComplete(this.Step);
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.IsComplete)));

        this.IsEmpty = Count == 0;
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.IsEmpty)));

        this.HasDueDate = this.Step.Deadline == null ? false : true;
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.HasDueDate)));

        if (this.Step.Deadline != null) {
            this.DueText = DateDisplay.DueText(this.Step.Deadline.Date);
            this.IsOverdue = DateDisplay.IsOverdue(this.Step.Deadline.Date) && !IsComplete;
        } else { this.DueText = ""; this.IsOverdue = false; }
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.DueText)));
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(this.IsOverdue)));

    }

    public StepGroup(Step step) {

        this.Step = step;
        foreach(Todo todo in step.Todos) {
            Add(todo);
        }
        Refresh();

    }

}
