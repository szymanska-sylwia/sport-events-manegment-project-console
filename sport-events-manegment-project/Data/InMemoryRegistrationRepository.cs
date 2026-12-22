using sport_events_manegment_project.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Data
{
    internal class InMemoryRegistrationRepository
    {
        public List<Registration> registrations = new List<Registration>();

        public Registration Save(Registration registration)
        {
            registrations.Add(registration);
            return registration;
        }

        public List<Registration> GetAll()
        {
            return new List<Registration>(registrations);
        }



    }
}
