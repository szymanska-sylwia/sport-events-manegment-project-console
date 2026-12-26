using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    public class SportEvent : Entity
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public int DisciplineId { get; set; }
        public int MaxParticipants { get; set; }
        public bool IsFinished => Date.Date < DateTime.Today;
    }
}
