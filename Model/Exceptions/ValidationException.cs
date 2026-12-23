using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public class ValidationException : SportEventsException
    {
        public ValidationException(string message) : base(message) { }
    }
}
