using System;
using System.Collections.Generic;
using System.Text;

namespace sport_events_manegment_project.Services.DTO
{
    public record AthleteDto(string FirstName, string LastName, DateTime DateOfBirth, string Email, string? Club = null);
}
