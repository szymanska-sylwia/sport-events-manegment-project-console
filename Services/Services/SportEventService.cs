using sport_events_manegment_project.DAL.Interfaces;
using sport_events_manegment_project.Model.Entities;
using sport_events_manegment_project.Model.Exceptions;
using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Services.Interfaces;

namespace sport_events_manegment_project.Services
{
    public class SportEventService : ISportEventService
    {
        private readonly IRepository<SportEvent> _sportEvents;
        private readonly IRepository<Discipline> _disciplines;
        private readonly IRegistrationRepository _registrations;

        public SportEventService(IRepository<SportEvent> sportEvents, IRepository<Discipline> disciplines,
            IRegistrationRepository registrations)
        {
            _sportEvents = sportEvents;
            _disciplines = disciplines;
            _registrations = registrations;
        }

        public async Task<SportEvent> AddAsync(SportEventDto dto)
        {
            Validate(dto);
            _ = await _disciplines.GetByIdAsync(dto.DisciplineId)
                ?? throw new NotFoundException("Dyscyplina", dto.DisciplineId);

            var sportEvent = new SportEvent
            {
                Name = dto.Name,
                Date = dto.Date,
                Location = dto.Location,
                DisciplineId = dto.DisciplineId,
                MaxParticipants = dto.MaxParticipants,
            };
            return await _sportEvents.AddAsync(sportEvent);
        }

        public async Task<SportEvent> GetAsync(int id) =>
            await _sportEvents.GetByIdAsync(id) ?? throw new NotFoundException("Wydarzenie", id);

        public Task<IReadOnlyList<SportEvent>> GetAllAsync() => _sportEvents.GetAllAsync();

        public async Task RemoveAsync(int id)
        {
            if (await _registrations.CountForEventAsync(id) > 0)
                throw new EntityInUseException("Wydarzenie", id, "ma zapisanych zawodników");
            if (!await _sportEvents.RemoveAsync(id))
                throw new NotFoundException("Wydarzenie", id);
        }

        private static void Validate(SportEventDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Location))
                throw new ValidationException("Nazwa i lokalizacja są wymagane.");
            if (dto.Date < DateTime.Today)
                throw new ValidationException("Data wydarzenia nie może być z przeszłości.");
            if (dto.Date > DateTime.Today.AddYears(2))
                throw new ValidationException("Data wydarzenia nie może być później niż za 2 lata.");
            if (dto.DisciplineId <= 0)
                throw new ValidationException("Id dyscypliny musi być liczbą dodatnią.");
            if (dto.MaxParticipants <= 0)
                throw new ValidationException("Limit uczestników musi być większy od 0.");
        }
    }
}