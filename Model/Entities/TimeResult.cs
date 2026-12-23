using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    public class TimeResult : Result
    {
        public TimeSpan Time { get; set; }
        public override double Score => Time.TotalSeconds;
        public override bool LowerIsBetter => true;
        public override string Display() => Time.ToString(@"mm\:ss\.ff");
    }
}
