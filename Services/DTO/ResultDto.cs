using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services.DTO
{
    public class ResultDto
    {
        private int _registrationId;
        private string? _resultType;
        private TimeSpan? _time;
        private double? _distaneMeters;
        private int? _points;

        public int RegistrationId { get { return _registrationId; } set { _registrationId = value; } }
        public string? ResultType { get { return _resultType; } set { _resultType = value; } }
        public TimeSpan? Time { get { return _time; } set { _time = value; } }
        public double? DistaneMeters { get { return _distaneMeters; } set { _distaneMeters = value; } }
        public int? Points { get { return _points; } set { _points = value; } }

    }
}
