using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    public class DistanceResult : Result
    {
        public double Meters { get; set; }
        public override double Score => Meters;
        public override bool LowerIsBetter => false;
        public override string Display() => $"{Meters:0.00} m";
    }
}
