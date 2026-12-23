using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services.DTO
{
    public class EventDto
    {
        private string? _name;
        private DateTime _date;
        private string? _location;
        private int _disciplineId;
        private int _maxParticipants;

        public string? Name { get { return _name; } set { _name = value; } }
        public DateTime Date { get { return _date; } set { _date = value; } }
        public string? Location { get { return _location; } set { _location = value; } }
        public int DisciplineId { get { return _disciplineId; } set { _disciplineId = value; } }
        public int MaxParticipants { get { return _maxParticipants; } set { _maxParticipants = value; } }
    }
}
