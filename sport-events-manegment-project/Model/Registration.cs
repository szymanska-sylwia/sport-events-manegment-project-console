using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model
{
    internal class Registration
    {
        private int _id;
        private int _eventId;
        private int _athleteId;
        private DateTime _registeredAt;

        public Registration(): this(0,0,0,new DateTime()) { }
        public Registration(int id, int eventId, int athleteId, DateTime registeredAt)
        {
            _id = id;
            _eventId = eventId;
            _athleteId = athleteId;
            _registeredAt = registeredAt;
        }

        public int Id { get { return _id; } set { _id = Id; } }
        public int EventId { get { return _eventId; } set { _eventId = EventId; } }
        public int AthleteId { get { return _athleteId; } set { _athleteId = AthleteId; } }
        public DateTime RegisteredAt { get { return _registeredAt; } set { _registeredAt = RegisteredAt; } }

    }
}
