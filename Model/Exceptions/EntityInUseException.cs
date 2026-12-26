using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public class EntityInUseException : BusinessRuleException
    {
        public EntityInUseException(string entity, int id, string reason)
            : base($"Nie można usunąć: {entity} o Id={id} {reason}.") { }
    }
}
