namespace IPS.Mapping;

using AutoMapper;
using IPS.Dtos;
using IPS.Models;

internal class MappingProfile : Profile
{
    public MappingProfile()
    {
        this.CreateMap<ScheduleInput, Schedule>();
        this.CreateMap<Schedule, ScheduleDetails>();
    }
}
