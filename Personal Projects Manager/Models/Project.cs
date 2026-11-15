using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Personal_Projects_Manager.Models;

[Table("Projects")]
public class Project {

    [PrimaryKey]
    public string Key { get; set; } = "";

    [MaxLength(100)]
    [NotNull]
    public string Name { get; set; } = "";
    [MaxLength(500)]
    public string? Description { get; set; } = "";

    public int NextStepNumber { get; set; } = 1;

    public ProjectStatus Status { get; set; }

    public Priority Priority { get; set; }

    public DateTime? DueDate { get; set; }

    public ReminderStage DueStage { get; set; }

    public DateTime CreatedAt { get; set; }

    public string StepsJson { get; set; } = "";

    public string TodosJson { get; set; } = "";
    [Ignore]
    public List<Step> Steps { get; set; } = new();


    public void PackJson() {
        StepsJson = JsonSerializer.Serialize(Steps);
        List<Todo> allTodos = new();
        foreach (Step step in Steps){
            allTodos.AddRange(step.Todos);
        }
        TodosJson = JsonSerializer.Serialize(allTodos);
    }

    public void UnpackJson() {

        List<Step> loadedSteps = ( string.IsNullOrWhiteSpace(StepsJson) ? new() : JsonSerializer.Deserialize<List<Step>> ( StepsJson) ?? new() );

        List<Todo> loadedTodos = ( string.IsNullOrWhiteSpace(TodosJson) ? new() : JsonSerializer.Deserialize<List<Todo>>(TodosJson) ?? new());
         
        foreach (Todo todo in loadedTodos) {
            foreach (Step step in loadedSteps) {
                if (todo.Key.StartsWith(step.Key + "-", StringComparison.Ordinal)) { step.Todos.Add(todo); break; }
            }
        }

        loadedSteps.Sort( (a,b) => a.Position.CompareTo(b.Position));
        foreach(Step step in loadedSteps) {
            step.Todos.Sort((a,b) => a.Position.CompareTo(b.Position) );
        }
        Steps = loadedSteps;
    }



}
