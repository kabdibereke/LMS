using AutoMapper;
using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Courses.Queries.GetCourseById;

public sealed class GetCourseByIdHandler 
    : IRequestHandler<GetCourseByIdQuery, CourseDto?>
{
    private readonly ICourseRepository _courses;
    private readonly IMapper _mapper;

    public GetCourseByIdHandler(ICourseRepository courses, IMapper mapper)
    {
        _courses = courses;
        _mapper = mapper;
    }

    public async Task<CourseDto?> Handle(GetCourseByIdQuery request, CancellationToken ct)
    {
        var course = await _courses.GetByIdAsync(new CourseId(request.CourseId), ct);
        return course is null ? null : _mapper.Map<CourseDto>(course);
    }
}