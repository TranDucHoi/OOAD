using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarAppointmentApp.Models
{
    public class AppointmentInput
    {
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public bool HasReminder { get; set; }
        public int ReminderMinutesBefore { get; set; }
    }
}
