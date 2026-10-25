using sport_events_manegment_project.Model;
using System;
using System.Collections.Generic;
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
            return athlets;
        }

        public Athlete FindById(int id)
        {
            //todo napisać kod
            return null;
        }
    }
}
