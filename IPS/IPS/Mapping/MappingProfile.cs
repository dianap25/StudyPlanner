namespace IPS.Mapping;

using AutoMapper;
using IPS.Dtos;
using IPS.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        this.CreateMap<ScheduleInput, Schedule>();
        this.CreateMap<Schedule, ScheduleDto>();
        this.CreateMap<Schedule, ScheduleDetails>()
                .ForMember(dest => dest.Courses, opt => opt
                    .MapFrom(src => src.ScheduleCourses
                        .Select(sc => sc.Course)));

        this.CreateMap<Course, CourseDetails>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Pl))
            .ForMember(dest => dest.ECTS, opt => opt.MapFrom(src => src.ECTS ?? 0))
            .ForMember(dest => dest.Faculty, opt => opt.MapFrom(src => src.Faculty.Name.Pl))
            .ForMember(dest => dest.Terms, opt => opt.MapFrom(src => src.Terms
                .Select(t => t.Name.EndsWith("Z") ? "Winter" : t.Name.EndsWith("L") ? "Summer" : "-")
                    .Distinct().ToList()));

        this.CreateMap<Course, ScheduleCourseDto>()
            .IncludeBase<Course, CourseDetails>();

        this.CreateMap<Course, CourseView>()
            .IncludeBase<Course, CourseDetails>()
            .ForMember(dest => dest.IsAdded, opt => opt.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Items.TryGetValue("ScheduleCourseIds", out var value) &&
                    value is IEnumerable<string> ids)
                {
                    return ids.Contains(src.Id);
                }

                return false;
            }));
    }
}
