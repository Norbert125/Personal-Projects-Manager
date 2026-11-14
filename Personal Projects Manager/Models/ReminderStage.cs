using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Projects_Manager.Models;

public enum ReminderStage {
    None, // no reminder sent
    WeekBefore, // reminder sent for a week before deadline
    DayBefore, // reminder sent for a day before deadline

    Overdue, // reminder sent for when the deadline is overdue
}
