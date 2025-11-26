namespace IPS.Dtos;

using System;

internal class ScheduleDetails
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int SemesterNumber { get; set; }

    public DateTime DateCreated { get; set; }
}
