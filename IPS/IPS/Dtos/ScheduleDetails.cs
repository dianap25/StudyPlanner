using System;

namespace IPS.Dtos;

public class ScheduleDetails
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int SemesterNumber { get; set; }
    public DateTime DateCreated { get; set; }
}
