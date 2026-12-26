using System;
using System.Collections.Generic;
using System.Text;

using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Model.Entities;

namespace sport_events_manegment_project.Services.Interfaces
{
    public interface IRegistrationService
    {
        Task<Registration> RegisterAsync(int eventId, int athleteId);
        Task<int> FreeSpotsAsync(int eventId);
    }
}
