using System;
using System.Collections.Generic;
using System.Text;
using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Model.Entities;

namespace sport_events_manegment_project.Services.Interfaces
{
    public interface IAthleteService
    {
        Task<Athlete> AddAsync(AthleteDto dto);
        Task<Athlete> GetAsync(int id);
        Task<IReadOnlyList<Athlete>> GetAllAsync();
        Task RemoveAsync(int id);
    }
}
