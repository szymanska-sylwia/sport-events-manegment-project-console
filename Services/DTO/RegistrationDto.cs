using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services.DTO
{
    public class RegistrationDto
    {
        private int _eventId;
        private int _athleteId;

        public int EventId { get { return _eventId; } set { _eventId = value; } }
        public int AthleteId { get { return _athleteId; } set { _athleteId = value; } }
    }
}
