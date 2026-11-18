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
        if (days > 14) { return "Due " + (DateTime.SpecifyKind(date, DateTimeKind.Utc).ToLocalTime().Date).ToShortDateString(); }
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
