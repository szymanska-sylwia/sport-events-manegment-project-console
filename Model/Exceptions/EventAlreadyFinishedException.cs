using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public class EventAlreadyFinishedException : BusinessRuleException
    {
        public EventAlreadyFinishedException(string name) : base($"Wydarzenie „{name}” już się odbyło.") { }
    }
}
