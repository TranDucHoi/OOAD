using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarAppointmentApp.Models
{
    public class GroupMeetingItem
    {
        public string Name { get; set; } = "";
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public int ParticipantCount { get; set; }

        public TimeSpan Duration => End - Start;

        public override string ToString()
        {
            return $"{Name} | {Start:dd/MM/yyyy HH:mm} - {End:HH:mm} | Participants: {ParticipantCount}";
        }
    }
}
