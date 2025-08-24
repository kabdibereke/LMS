using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Courses.Commands.AddLesson;

public sealed class AddLessonHandler : IRequestHandler<AddLessonCommand>
{
    private readonly ICourseRepository _courses;

    public AddLessonHandler(ICourseRepository courses) => _courses = courses;

    public async Task Handle(AddLessonCommand request, CancellationToken ct)
    {
        var courseId = new CourseId(request.CourseId);
        var course = await _courses.GetByIdAsync(courseId, ct)
                     ?? throw new InvalidOperationException("Course not found.");

        course.AddLesson(request.ModuleId, request.Title, request.ContentRef, request.Order);

        await _courses.SaveChangesAsync(ct);
        
    }
}