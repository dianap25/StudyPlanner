using AutoMapper;
using IPS.Dtos;
using IPS.Models;

namespace IPS.Mapping;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ScheduleInput, Schedule>();
        CreateMap<Schedule, ScheduleDto>();

        this.CreateMap<Schedule, ScheduleDetails>()
            .ForMember(dest => dest.Courses, opt => opt
                .MapFrom(src => src.ScheduleCourses
                    .Select(sc => sc.Course)));



        CreateMap<Course, CourseDetails>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Pl))
            .ForMember(dest => dest.Ects, opt => opt.MapFrom(src => src.Ects ?? 0))
            .ForMember(dest => dest.Faculty, opt => opt.MapFrom(src => src.Faculty.Name.Pl))
            .ForMember(dest => dest.Terms, opt => opt.MapFrom(src => src.Terms
                .Select(t =>
                    t.Name.EndsWith('Z'.ToString(), StringComparison.Ordinal) ? "Winter" :
                    t.Name.EndsWith('L'.ToString(), StringComparison.Ordinal) ? "Summer" : "-")
                .Distinct()
                .ToList()));



        CreateMap<Schedule, ScheduleDetails>()
            .ForMember(dest => dest.Courses, opt => opt.MapFrom(src => src.ScheduleCourses.Select(sc => sc.Course)))
            .AfterMap((src, dest) =>
            {
                var byCourseId = src.ScheduleCourses.ToDictionary(sc => sc.CourseId);

                foreach (var dto in dest.Courses)
                {
                    if (string.IsNullOrEmpty(dto.Id))
                        continue;

                    if (byCourseId.TryGetValue(dto.Id, out var sc))
                    {
                        dto.Note = sc.Note?.Value;
                        dto.NoteType = sc.Note?.Type;
                    }
                }
            });

        CreateMap<Course, ScheduleCourseDto>()
            .IncludeBase<Course, CourseDetails>();


        CreateMap<Course, CourseView>()
            .IncludeBase<Course, CourseDetails>()
            .ForMember(dest => dest.IsAdded, opt => opt.MapFrom((src, _, _, context) =>
            {
                if (context.Items.TryGetValue("ScheduleCourseIds", out var value) &&
                    value is IEnumerable<string> ids)
                {
                    return ids.Contains(src.Id);
                }

                return false;
            }));

        CreateMap<ScheduleCourse, CourseProgClassDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Course.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Course.Name.Pl))
            .ForMember(dest => dest.Ects, opt => opt.MapFrom(src => src.Course.Ects))
            .ForMember(dest => dest.ProgrammeClass, opt => opt.MapFrom(src => src.ProgrammeClass!.Name));
    }
}
