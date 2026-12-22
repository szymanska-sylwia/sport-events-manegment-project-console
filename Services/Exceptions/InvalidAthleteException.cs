using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Exceptions
{
    internal class InvalidAthleteException : Exception
    {
        public InvalidAthleteException(string message) : base(message) { }
    }
}
