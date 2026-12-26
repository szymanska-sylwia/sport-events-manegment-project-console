using System;
using System.Collections.Generic;
using System.Text;

using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Model.Entities;

namespace sport_events_manegment_project.Services.Interfaces
{
    public interface IDisciplineService
    {
        Task<Discipline> AddAsync(DisciplineDto dto);
        Task<Discipline> GetAsync(int id);
        Task<IReadOnlyList<Discipline>> GetAllAsync();
        Task RemoveAsync(int id);
    }
}
