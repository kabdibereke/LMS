using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Courses.Commands.PublishCourse;

public sealed class PublishCourseHandler : IRequestHandler<PublishCourseCommand>
{
    private readonly ICourseRepository _courses;

    public PublishCourseHandler(ICourseRepository courses) => _courses = courses;

    public async Task Handle(PublishCourseCommand request, CancellationToken ct)
    {
        var id = new CourseId(request.CourseId);
        var course = await _courses.GetByIdAsync(id, ct)
                     ?? throw new InvalidOperationException("Course not found.");

        course.Publish();

        await _courses.SaveChangesAsync(ct);
        
    }
}