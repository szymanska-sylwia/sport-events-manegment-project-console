using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{

    public abstract class Athlete : Person
    {
       public string? Club { get; set; }
       public override string Role => "Zawodnik";
    }
}
