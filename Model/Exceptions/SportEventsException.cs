using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public abstract class SportEventsException : Exception
    {
        protected SportEventsException(string message, Exception? inner = null) : base(message, inner) { }
    }
}
