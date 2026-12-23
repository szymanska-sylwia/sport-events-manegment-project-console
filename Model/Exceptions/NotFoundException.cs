using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Exceptions
{
    public class NotFoundException : SportEventsException
    {
        public NotFoundException(string entity, int id) : base($"{entity} o Id={id} nie istnieje.") { }
    }
}
