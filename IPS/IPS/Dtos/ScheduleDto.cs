namespace IPS.Dtos;

using System;

public class ScheduleDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int SemesterNumber { get; set; }

    public DateTime DateCreated { get; set; }

}
