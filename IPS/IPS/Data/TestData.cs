using IPS.Models;

namespace IPS.Data;

public sealed class TestData
{
    private static readonly Lazy<TestData> InstanceLazy = new(() => new TestData());

    public static TestData Instance => InstanceLazy.Value;
    
    public IReadOnlyList<Schedule> Schedules { get; }
    

    private TestData()
    {
        Schedules = new List<Schedule>
        {
            new Schedule
            {
                Id = 1,
                Name = "Test",
                SemesterNumber = 1,
                UserId = 123,
                Requirements = new List<Requirement>
                {
                    new Requirement
                    {
                        Id = 1,
                        Class = new ProgrammeClass { Id = 1, Name = "Matematyka" },
                        Ects = 5
                    },
                    new Requirement
                    {
                        Id = 2,
                        Class = new ProgrammeClass { Id = 1, Name = "Matematyka" },
                        Ects = 3
                    }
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
                    new Requirement
                    {
                        Id = 3,
                        Class = new ProgrammeClass { Id = 1, Name = "Matematyka" },
                        Ects = 5
                    },
                    new Requirement
                    {
                        Id = 4,
                        Class = new ProgrammeClass { Id = 1, Name = "Matematyka" },
                        Ects = 3
                    }
                }
            }
        };
    }
}
