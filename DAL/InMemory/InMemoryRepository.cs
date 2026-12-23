using sport_events_manegment_project.DAL.Interfaces;
using sport_events_manegment_project.Model.Exceptions;
using sport_events_manegment_project.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.DAL.InMemory
{
    public abstract class InMemoryRepository<T> : IRepository<T> where T : Entity
    {
        protected readonly List<T> Items = new();
        private int _nextId = 1;
        public Task<IReadOnlyList<T>> GetAllAsync() =>
        Task.FromResult<IReadOnlyList<T>>(Items.ToList());
        public Task<T?> GetByIdAsync(int id) =>
        Task.FromResult(Items.FirstOrDefault(x => x.Id == id)); // LINQ zamiast pętli foreach
        public Task<T> AddAsync(T entity)
        {
            entity.Id = _nextId++;
            Items.Add(entity);
            return Task.FromResult(entity);
        }
        public Task UpdateAsync(T entity)
        {
            int index = Items.FindIndex(x => x.Id == entity.Id);
            if (index < 0) 
                throw new NotFoundException(typeof(T).Name, entity.Id);
            Items[index] = entity;
            return Task.CompletedTask;
        }
        public Task<bool> RemoveAsync(int id) =>
        Task.FromResult(Items.RemoveAll(x => x.Id == id) > 0);
    }
}
