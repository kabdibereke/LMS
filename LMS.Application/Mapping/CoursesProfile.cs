using AutoMapper;
using LMS.Application.Contracts.Courses;
using LMS.Application.Courses.Commands.CreateCourse;

namespace LMS.Application.Mapping;

public sealed class CoursesProfile : Profile
{
    public CoursesProfile()
    {

        CreateMap<CreateCourseRequest, CreateCourseCommand>();

       
        CreateMap<CreateCourseResult, CreateCourseResponse>();
    }
}