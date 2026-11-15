using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Projects_Manager.Models;

public static class DateDisplay {

    public static DateTime ToStorage(DateTime date) {
        return date.ToUniversalTime();
    }

    public static int DaysFromToday(DateTime date) {
        var today = DateTime.Today;
        var diff = DateTime.SpecifyKind(date,DateTimeKind.Utc).ToLocalTime().Date - today;
        return diff.Days;
    }

    public static string DueText(DateTime date) {
        var days = DaysFromToday(date);
        if (days >= 14) { return date.ToShortDateString(); }
        if (days == 0) { return "Due Today!!!"; }
        if (days == 1) { return "Due Tomorrow!!!"; }
        if (days >= 2) { return "Due in " + days + " days!"; }
        return (days * -1) + " days overdue!!!";
    }

    public static bool IsOverdue(DateTime date) {
        return DaysFromToday(date) < 0;
    }


}
