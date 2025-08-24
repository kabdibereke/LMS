using AutoMapper;
using LMS.Application.Courses.Queries.GetCourseById;
using LMS.Application.Students.Queries.GetStudentById;
using LMS.Domain.Entities;

namespace LMS.Application.Mapping;

public sealed class QueriesProfile : Profile
{
    public QueriesProfile()
    {
        // Course → CourseDto
        CreateMap<Course, CourseDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id.Value));
        CreateMap<Module, ModuleDto>();
        CreateMap<Lesson, LessonDto>();

        // Student → StudentDto
        CreateMap<Student, StudentDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id.Value));
    }
}