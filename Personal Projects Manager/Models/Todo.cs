using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Personal_Projects_Manager.Models;

public partial class Todo : ObservableObject {

    [ObservableProperty]
    private string key = "";

    [ObservableProperty]
    private string title = "";

    [ObservableProperty]
    private string? description;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOverdue))]
    private bool isDone;

    [ObservableProperty] 
    [NotifyPropertyChangedFor(nameof(HasDueDate), nameof(DueText),nameof(IsOverdue))]
    private Deadline? deadline;

    [ObservableProperty]
    private DateTime? completedAt;

    [ObservableProperty]
    private int position;


    [ObservableProperty]
    [property: JsonIgnore]
    private bool isDraging;

    [ObservableProperty]
    [property: JsonIgnore]
    private bool isDropTarget;


    [JsonIgnore]
    public bool HasDueDate  { get => Deadline != null; }

    [JsonIgnore]
    public string DueText { get => Deadline != null ?  DateDisplay.DueText(Deadline.Date) : ""; }

    [JsonIgnore]
    public bool IsOverdue { get => Deadline != null && !IsDone && DateDisplay.IsOverdue(Deadline.Date); }





}
