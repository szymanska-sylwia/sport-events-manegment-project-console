using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    public abstract class Result : Entity
    {
        public int RegistrationId { get; set; }
        public abstract double Score { get; }
        public abstract bool LowerIsBetter { get; }
        public abstract string Display();
        public bool IsBetterThan(Result other) =>
        LowerIsBetter ? Score < other.Score : Score > other.Score;

    }
}
