using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    public class Registration : Entity
    {
        public int EventId { get; set; }
        public int AthleteId { get; set; }
        public DateTime RegisteredAt { get; set; }
    }
}
