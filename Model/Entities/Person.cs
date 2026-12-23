using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Model.Entities
{
    public abstract class Person : Entity
    {
        private string _firstName = string.Empty;
        private string _email = string.Empty;
        public string FirstName
        {
            get => _firstName;
            set => _firstName = string.IsNullOrWhiteSpace(value) ? 
                throw new ArgumentException("Imię nie może być puste.") : value.Trim();
        }
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Email
        {
            get => _email;
            set => _email = value.Contains('@') ? 
                value.Trim() : throw new ArgumentException("Niepoprawny e-mail.");
        }
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
        public string FullName => $"{FirstName} {LastName}";
        public abstract string Role { get; }
        public override string ToString() => $"[{Id}] {FullName} ({Role}, {Age} lat)";
    }
}
