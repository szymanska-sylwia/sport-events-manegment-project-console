using sport_events_manegment_project.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.DAL.Interfaces
{
    public interface IRegistrationRepository : IRepository<Registration>
    {
        Task<int> CountForEventAsync(int eventId);
        Task<bool> ExistsAsync(int eventId, int athleteId);
        Task<bool> AnyForAthleteAsync(int athleteId);
    }
}
