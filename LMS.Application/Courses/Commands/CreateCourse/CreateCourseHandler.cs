using LMS.Domain.Entities;
using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Courses.Commands.CreateCourse;

public sealed class CreateCourseHandler : IRequestHandler<CreateCourseCommand, CreateCourseResult>
{
    private readonly ICourseRepository _courses;

    public CreateCourseHandler(ICourseRepository courses) => _courses = courses;

    public async Task<CreateCourseResult> Handle(CreateCourseCommand request, CancellationToken ct)
    {
        var course = Course.Create(CourseId.New(), request.Title, request.Description ?? string.Empty,DateTime.UtcNow);

        await _courses.AddAsync(course, ct);
        await _courses.SaveChangesAsync(ct);

        return new CreateCourseResult(course.Id.Value, course.Title, course.CreatedAtUtc);
    }
}