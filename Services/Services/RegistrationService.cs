using sport_events_manegment_project.DAL.Interfaces;
using sport_events_manegment_project.Model.Entities;
using sport_events_manegment_project.Model.Exceptions;
using sport_events_manegment_project.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IRegistrationRepository _registrations;
        private readonly IRepository<SportEvent> _events;
        private readonly IRepository<Athlete> _athletes;
        public RegistrationService(IRegistrationRepository registrations,
        IRepository<SportEvent> events, IRepository<Athlete> athletes)
        {
            _registrations = registrations; 
            _events = events; 
            _athletes = athletes;
        }
        public async Task<Registration> RegisterAsync(int eventId, int athleteId)
        {
            var ev = await _events.GetByIdAsync(eventId) ?? throw new NotFoundException("Wydarzenie", eventId);
            _ = await _athletes.GetByIdAsync(athleteId) ?? throw new NotFoundException("Zawodnik", athleteId);
            if (ev.IsFinished)
                throw new EventAlreadyFinishedException(ev.Name);
            if (await _registrations.ExistsAsync(eventId, athleteId))
                throw new DuplicateRegistrationException();
            if (await _registrations.CountForEventAsync(eventId) >= ev.MaxParticipants)
                throw new EventFullException(ev.Name, ev.MaxParticipants);
            return await _registrations.AddAsync(new Registration
            { EventId = eventId, AthleteId = athleteId, RegisteredAt = DateTime.Now });
        }
        public async Task<int> FreeSpotsAsync(int eventId)
        {
            var ev = await _events.GetByIdAsync(eventId) ?? throw new NotFoundException("Wydarzenie", eventId);
            return ev.MaxParticipants - await _registrations.CountForEventAsync(eventId);

        }
    }
}
