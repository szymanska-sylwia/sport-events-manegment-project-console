using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public abstract class BusinessRuleException : SportEventsException
    {
        protected BusinessRuleException(string message) : base(message) { }
    }
}
