using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model
{
    internal class Athlete
    {
        private int _id;
        private string? _firstName;
        private string? _lastName;
        private DateTime _dateOfBirth;
        private string? _email;

        public Athlete() : this(0, string.Empty, string.Empty, new DateTime(), string.Empty) { }

        public Athlete(int id, string? firstName, string? lastName, DateTime dateOfBirth, string? email)
        {
            _id = id;
            _firstName = firstName;
            _lastName = lastName;
            _dateOfBirth = dateOfBirth;
            _email = email;
        }

        public int Id { get { return _id; } set { _id = Id; } }
        public string? FirstName { get { return _firstName; } set { _firstName = FirstName; } }
        public string? LastName { get { return _lastName; } set { _lastName = LastName; } }
        public DateTime DateOfBirth { get { return _dateOfBirth; } set { _dateOfBirth = DateOfBirth; } }
        public string? Email { get { return _email; } set { _email = Email; } }

    }
}
