using sport_events_manegment_project.DAL.Interfaces;
using sport_events_manegment_project.Model.Entities;
using sport_events_manegment_project.Model.Exceptions;
using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Services.Interfaces;

namespace sport_events_manegment_project.Services
{
    public class AthleteService : IAthleteService
    {
        private readonly IRepository<Athlete> _athletes;
        private readonly IRegistrationRepository _registrations;

        public AthleteService(IRepository<Athlete> athletes, IRegistrationRepository registrations)
        {
            _athletes = athletes;
            _registrations = registrations;
        }

        public async Task<Athlete> AddAsync(AthleteDto dto)
        {
            Validate(dto);
            var athlete = new Athlete
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DateOfBirth = dto.DateOfBirth,
                Email = dto.Email,
                Club = dto.Club
            };
            return await _athletes.AddAsync(athlete);
        }

        public async Task<Athlete> GetAsync(int id) =>
            await _athletes.GetByIdAsync(id) ?? throw new NotFoundException("Zawodnik", id);

        public Task<IReadOnlyList<Athlete>> GetAllAsync() => _athletes.GetAllAsync();

        public async Task RemoveAsync(int id)
        {
            if (await _registrations.AnyForAthleteAsync(id))
                throw new EntityInUseException("Zawodnik", id, "jest zapisany na wydarzenie");
            if (!await _athletes.RemoveAsync(id))
                throw new NotFoundException("Zawodnik", id);
        }

        private static void Validate(AthleteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                throw new InvalidAthleteException("Imię i nazwisko są wymagane.");
            if (dto.DateOfBirth > DateTime.Today)
                throw new InvalidAthleteException("Data urodzenia nie może być z przyszłości.");
            if (dto.DateOfBirth < DateTime.Today.AddYears(-100))
                throw new InvalidAthleteException("Niepoprawna data urodzenia.");
            if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@'))
                throw new InvalidAthleteException("Niepoprawny e-mail.");
        }
    }
}