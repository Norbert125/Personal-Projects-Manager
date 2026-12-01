namespace Personal_Projects_Manager.Models;

using System.Globalization;
public static class DateDisplay {

    public static string DateFormat { get; set; } = "Device default";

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
        if (days > 14) { 
            var local = DateTime.SpecifyKind(date, DateTimeKind.Utc).ToLocalTime().Date;
            var pattern = DateFormat switch {
                "Nov 24, 2026" => "MMM d, yyyy",
                "24.11.2026" => "dd.MM.yyyy",
                "2026-11-24" => "yyyy-MM-dd",
                _ => ""
            };
            if (pattern == "") { return "Due " + local.ToShortDateString(); }
            return "Due " + local.ToString(pattern, CultureInfo.InvariantCulture);
        }
        if (days == 0) { return "Due TODAY"; }
        if (days == 1) { return "Due TOMORROW"; }
        if (days >= 2) { return "Due in " + days + " days"; }
        if (days == -1 ) { return "1 day overdue"; }
        return (days * -1) + " days overdue";
    }

    public static bool IsOverdue(DateTime date) {
        return DaysFromToday(date) < 0;
    }


}
