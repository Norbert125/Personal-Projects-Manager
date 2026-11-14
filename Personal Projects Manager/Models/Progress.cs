using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Projects_Manager.Models;

public static class Progress {

    public static (int Done, int Total) ForStep(Step step) {
        if (step.Todos.Count == 0) { return step.IsDone ? (1,1) : (0 , 1); }
        int dones = step.Todos.Count(todo => todo.IsDone);
        int total = step.Todos.Count();

        return (dones, total);
    }

    public static (int Done, int Total) ForProject(Project project) {
        int dones = 0;
        int total = 0;
        foreach(Step step in project.Steps) {
            var stepResult = ForStep(step);
            dones += stepResult.Done;
            total += stepResult.Total;
        }
        return (dones, total);
    }

    public static double Fraction(int done, int total) {
        if (total == 0) { return 0; }
        double fraction = (double)done / total;
        return fraction;
    }


    public static bool IsStepComplete(Step step) {
        var stepStats = ForStep(step);
        if (Fraction(stepStats.Done, stepStats.Total) == 1) {
            return true;
        }
        return false;

    }
}
