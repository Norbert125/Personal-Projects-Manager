using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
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

    [JsonIgnore]
    public bool HasDueDate  { get => Deadline != null; }

    [JsonIgnore]
    public string DueText { get => HasDueDate ?  DateDisplay.DueText(Deadline.Date) : ""; }

    [JsonIgnore]
    public bool IsOverdue { get => HasDueDate && !IsDone && DateDisplay.IsOverdue(Deadline.Date); }





}
