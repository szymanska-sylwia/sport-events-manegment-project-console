using sport_events_manegment_project.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Data
{
    internal class InMemoryDisciplineRepository
    {
        private List<Discipline> discipline = new List<Discipline>();

        public Discipline Save(Discipline disciplin)
        {
            discipline.Add(disciplin);
            return disciplin;
        }

        public List<Discipline> GetAll()
        {
            return new List<Discipline>(discipline);
        }

        public Discipline FindById(int id)
        {
            return discipline.FirstOrDefault(a => a.Id == id);
        }

        public bool RemoveById(int id)
        {
            Discipline? disciplineToRemove = FindById(id);

            if (disciplineToRemove == null)
            {
                return false;
            }

            discipline.Remove(disciplineToRemove);
            return true;
        }
    }
}
