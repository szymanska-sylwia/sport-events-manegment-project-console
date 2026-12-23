using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public class EventFullException : BusinessRuleException
    {
        public EventFullException(string name, int limit) : base($"Brak miejsc na „{name}” (limit {limit}).") { }
    }
}
