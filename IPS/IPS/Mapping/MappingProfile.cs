using AutoMapper;
using IPS.Dtos;
using IPS.Models;

namespace IPS.Mapping;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        CreateMap<ScheduleInput, Schedule>();
        CreateMap<Schedule, ScheduleDetails>();
    }
}
