using sport_events_manegment_project.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services.DTO
{
    public record DisciplineDto(string Name, ResultKind ResultKind);
}
