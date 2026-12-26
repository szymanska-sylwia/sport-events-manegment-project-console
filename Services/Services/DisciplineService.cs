using sport_events_manegment_project.DAL.Interfaces;
using sport_events_manegment_project.Model.Entities;
using sport_events_manegment_project.Model.Exceptions;
using sport_events_manegment_project.Services.DTO;
using sport_events_manegment_project.Services.Interfaces;

namespace sport_events_manegment_project.Services
{
    public class DisciplineService : IDisciplineService
    {
        private readonly IRepository<Discipline> _disciplines;
        private readonly IRepository<SportEvent> _events;

        public DisciplineService(IRepository<Discipline> disciplines, IRepository<SportEvent> events)
        {
            _disciplines = disciplines;
            _events = events;
        }

        public async Task<Discipline> AddAsync(DisciplineDto dto)
        {
            Validate(dto);

            var all = await _disciplines.GetAllAsync();
            if (all.Any(d => d.Name.Equals(dto.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new ValidationException($"Dyscyplina „{dto.Name}” już istnieje.");

            var discipline = new Discipline
            {
                Name = dto.Name.Trim(),
                ResultKind = dto.ResultKind
            };
            return await _disciplines.AddAsync(discipline);
        }

        public async Task<Discipline> GetAsync(int id) =>
            await _disciplines.GetByIdAsync(id) ?? throw new NotFoundException("Dyscyplina", id);

        public Task<IReadOnlyList<Discipline>> GetAllAsync() => _disciplines.GetAllAsync();

        public async Task RemoveAsync(int id)
        {
            var events = await _events.GetAllAsync();
            if (events.Any(e => e.DisciplineId == id))
                throw new EntityInUseException("Dyscyplina", id, "jest używana przez wydarzenia");
            if (!await _disciplines.RemoveAsync(id))
                throw new NotFoundException("Dyscyplina", id);
        }

        private static void Validate(DisciplineDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ValidationException("Nazwa dyscypliny jest wymagana.");
            if (!Enum.IsDefined(dto.ResultKind))
                throw new ValidationException($"Nieznany rodzaj wyniku: {dto.ResultKind}.");
        }
    }
}