using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public class DuplicateRegistrationException : BusinessRuleException
    {
        public DuplicateRegistrationException() : base("Zawodnik jest już zapisany na to wydarzenie.") { }
    }
}
