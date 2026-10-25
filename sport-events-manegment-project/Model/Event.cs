using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace sport_events_manegment_project.Model
{
    internal class Event
    {
        private int _id;
        private string? _name;
        private DateTime _date;
        private string? _location;
        private int _disciplineId;
        private int _maxParticipants;

        public Event() : this(0, string.Empty, new DateTime(), string.Empty, 0,0) { }
        public Event(int id, string? name, DateTime date, string? location, int disciplineId, int maxParticipants)
        {
            _id = id;
            _name = name;
            _date = date;
            _location = location;
            _disciplineId = disciplineId;
            _maxParticipants = maxParticipants;
        }

        public int Id { get { return _id; } set { _id = Id; } }
        public string? Name { get { return _name; } set { _name = Name; } }
        public DateTime Date { get { return _date; } set { _date = Date; } }
        public string? Location { get { return _location; } set { _location = Location; } }
        public int DisciplineId { get { return _disciplineId; } set { _disciplineId = DisciplineId; } }
        public int MaxParticipants { get { return _maxParticipants; } set { _maxParticipants = MaxParticipants; } }
    }
}
