using System;
using System.Collections.Generic;
using System.Text;

using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Model.Entities;

namespace sport_events_manegment_project.Services.Interfaces
{
    public interface ISportEventService
    {
        Task<SportEvent> AddAsync(SportEventDto dto);
        Task<SportEvent> GetAsync(int id);
        Task<IReadOnlyList<SportEvent>> GetAllAsync();
        Task RemoveAsync(int id);
    }
}
