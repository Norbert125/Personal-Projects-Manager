using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Personal_Projects_Manager.Models;

public partial class Step : ObservableObject {

    [ObservableProperty]
    private string key = "";

    [ObservableProperty]
    private string name = "";

    [ObservableProperty]
    private int nextTodoNumber = 1;

    [ObservableProperty]
    private string? notes = "";

    [ObservableProperty]
    private int position;

    [ObservableProperty]
    private bool isDone;

    [ObservableProperty]
    private Deadline? deadline;

    [JsonIgnore]
    public List<Todo> Todos { get; set; } = new();

}
