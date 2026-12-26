using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public class InvalidAthleteException : ValidationException
    {
        public InvalidAthleteException(string message) : base(message) { }
    }
}
