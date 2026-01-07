using IPS.Models;
namespace IPS.Data;

public class TestData
{
    private static TestData _instance;
    
    public static TestData Instance => _instance ??= new TestData();
    public List<Schedule> Schedules = new()
    {
        new Schedule
        {
            Id = 1,
            Name = "Test",
            SemesterNumber = 1,
            UserId = 123,
            Requirements = new List<Requirement>
            {
                new Requirement { Id = 1, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 5 },
                new Requirement { Id = 2, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 3 }
            }

        },
        new Schedule
        {

            Id = 2,
            Name = "Test2",
            SemesterNumber = 2,
            UserId = 123,
            Requirements = new List<Requirement>
            {
                new Requirement { Id = 3, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 5 },
                new Requirement { Id = 4, Class = new ProgrammeClass {Id = 1, Name = "Matematyka"}, ECTS = 3 }
            }
        }
    };
}
