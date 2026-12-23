using sport_events_manegment_project.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    public class Discipline : Entity
    {
        public string Name { get; set; } = string.Empty;
        public ResultKind ResultKind { get; set; }
        public override string ToString() => $"[{Id}] {Name} ({ResultKind})";


    }
}
