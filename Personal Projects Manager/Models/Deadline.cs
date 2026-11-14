using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Projects_Manager.Models;

public record Deadline {
    public DateTime Date; // the date of the deadline
    public ReminderStage Stage; // the stage of the reminder for the deadline
}
