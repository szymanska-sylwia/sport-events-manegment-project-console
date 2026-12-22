using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.DTO
{
    internal class RegistrationDTO
    {
        private int _eventId;
        private int _athleteId;

        public int EventId { get { return _eventId; } set { _eventId = value; } }
        public int AthleteId { get { return _athleteId; } set { _athleteId = value; } }
    }
}
