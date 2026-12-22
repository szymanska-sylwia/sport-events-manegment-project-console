using sport_events_manegment_project.Exceptions;
using sport_events_manegment_project.Model;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace sport_events_manegment_project.Data
{
    internal class InMemoryAthletRepository
    {
        private List<Athlete> athlets = new List<Athlete>();

        public Athlete Save(Athlete athlet) {
            athlets.Add(athlet);
            return athlet;
        }

        public List<Athlete> GetAll()
        {
            return new List<Athlete>(athlets);
        }

        public Athlete FindById(int id)
        {
            foreach(Athlete athlet in athlets)
            {
                if(athlet.Id == id)
                {
                    return athlet;
                }
            }
            return null;
        }

        public bool RemoveById(int id)
        {
            Athlete athlete = FindById(id);

            if (athlete == null)
            {
                return false;
            }

            athlets.Remove(athlete);
            return true;
        }
    }
}
