namespace IPS.Mapping;

using AutoMapper;
using IPS.Dtos;
using IPS.Models;

public class MappingProfile: Profile
{
    public MappingProfile()
    {
        CreateMap<ScheduleInput, Schedule>();
        CreateMap<Schedule, ScheduleDetails>();
    }
}
