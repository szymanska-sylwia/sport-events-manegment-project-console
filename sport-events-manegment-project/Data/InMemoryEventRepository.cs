using sport_events_manegment_project.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Data
{
    internal class InMemoryEventRepository
    {
        private List<Event> sportEvents = new List<Event>();

        public Event Save(Event sportEvent){
            sportEvents.Add(sportEvent);
            return sportEvent;
        }

        public List<Event> GetAll()
        {
            return new List<Event>(sportEvents);
        }

        public Event FindById(int id)
        {
            foreach(Event sportEvent in sportEvents)
            {
                if (sportEvent.Id == id )
                {
                    return sportEvent;
                }
            }
            return null;
        }

    }
}
