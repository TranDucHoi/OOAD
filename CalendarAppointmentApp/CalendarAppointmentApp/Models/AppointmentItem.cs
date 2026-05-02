using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarAppointmentApp.Models
{
    public class AppointmentItem
    {
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public bool HasReminder { get; set; }
        public int ReminderMinutesBefore { get; set; }

        public string Status { get; set; } = "Personal Appointment";

        public string StartText => Start.ToString("dd/MM/yyyy HH:mm");
        public string EndText => End.ToString("dd/MM/yyyy HH:mm");

        public string ReminderText
        {
            get
            {
                if (!HasReminder)
                    return "Không có";

                return $"{ReminderMinutesBefore} phút trước";
            }
        }
    }
}
