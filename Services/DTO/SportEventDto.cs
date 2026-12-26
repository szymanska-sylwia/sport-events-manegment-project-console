using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services.DTO
{
    public record SportEventDto(string Name, DateTime Date, string Location, int DisciplineId, int MaxParticipants);
}
