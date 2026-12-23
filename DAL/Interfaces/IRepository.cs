using System;
using System.Collections.Generic;
using System.Text;
using sport_events_manegment_project.Model.Entities;

namespace sport_events_manegment_project.DAL.Interfaces
{
    public interface IRepository<T> where T: Entity
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task<bool> RemoveAsync(int id);
    }
}
