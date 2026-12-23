using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    internal class PointsResult : Result
    {
        public int Points { get; set; }
        public override double Score => Points;
        public override bool LowerIsBetter => false;
        public override string Display() => $"{Points} pkt";
    }
}
