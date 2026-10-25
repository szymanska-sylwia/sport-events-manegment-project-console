using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model
{
    internal class Result
    {
        private int _id;
        private int _registrationId;
        private string? _resultType;
        private TimeSpan? _time;
        private double? _distaneMeters;
        private int? _points;

        public Result() : this(0, 0, string.Empty, new TimeSpan(), 0.0, 0) { }
        public Result(int id, int registrationId, string? resultType, TimeSpan time, double distanceMeters, int points)
        {
            _id = id;
            _registrationId = registrationId;
            _resultType = resultType;
            _time = time;
            _distaneMeters = distanceMeters;
            _points = points;
        }

        public int Id { get { return _id; } set { _id = Id; } }
        public int RegistrationId { get { return _registrationId; } set { _registrationId = RegistrationId; } }
        public string? ResultType { get { return _resultType; } set { _resultType = ResultType; } }
        public TimeSpan? Time { get { return _time; } set { _time = Time; } }
        public double? DistaneMeters { get { return _distaneMeters; } set { _distaneMeters = DistaneMeters; } }
        public int? Points { get { return _points; } set { _points = Points; } }
    }
}
