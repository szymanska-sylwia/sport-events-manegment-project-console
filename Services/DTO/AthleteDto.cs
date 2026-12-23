using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services.DTO
{
    public class AthleteDto
    {
        private string? _firstName;
        private string? _lastName;
        private DateTime _dateOfBirth;
        private string? _email;


        public AthleteDto(string? firstName, string? lastName, DateTime dateOfBirth, string? email)
        {
            _firstName = firstName;
            _lastName = lastName;
            _dateOfBirth = dateOfBirth;
            _email = email;
        }


        public string? FirstName { get { return _firstName; } set { _firstName = value; } }
        public string? LastName { get { return _lastName; } set { _lastName = value; } }
        public DateTime DateOfBirth { get { return _dateOfBirth; } set { _dateOfBirth = value; } }
        public string? Email { get { return _email; } set { _email = value; } }
    }
}
