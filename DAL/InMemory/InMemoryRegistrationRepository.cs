using sport_events_manegment_project.DAL.InMemory;
using sport_events_manegment_project.DAL.Interfaces;
using sport_events_manegment_project.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.DAL.InMemory
{
    public class InMemoryRegistrationRepository: InMemoryRepository<Registration>, IRegistrationRepository
    {
        public Task<int> CountForEventAsync(int eventId) =>
         Task.FromResult(Items.Count(r => r.EventId == eventId));
        public Task<bool> ExistsAsync(int eventId, int athleteId) =>
        Task.FromResult(Items.Any(r => r.EventId == eventId && r.AthleteId == athleteId));
        public Task<bool> AnyForAthleteAsync(int athleteId) =>
        Task.FromResult(Items.Any(r => r.AthleteId == athleteId));
    }
}
