namespace IPS.Data;

using IPS.Models;
public static class TestData
{
    public static List<Schedule> Schedules = new()
    {
        new Schedule
        {
            Id = 1,
            Name = "Test",
            SemesterNumber = 1,
            UserId = "abc",
            Requirements = new ScheduleRequirements
            {
                Requirements = new()
                {
                    new Requirement { Id = 1, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 5 },
                    new Requirement { Id = 2, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 3 }
                }
            }
        },
        new Schedule
        {

            Id = 2,
            Name = "Test2",
            SemesterNumber = 2,
            UserId = "bb",
            Requirements = new ScheduleRequirements
            {
                Requirements = new()
                {
                    new Requirement { Id = 3, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 5 },
                    new Requirement { Id = 4, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 3 }
                }
            }
        }
    };
}
