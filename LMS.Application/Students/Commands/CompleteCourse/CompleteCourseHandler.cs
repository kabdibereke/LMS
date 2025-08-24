using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Students.Commands.CompleteCourse;

public sealed class CompleteCourseHandler : IRequestHandler<CompleteCourseCommand>
{
    private readonly IStudentRepository _students;
    private readonly ICourseRepository _courses;

    public CompleteCourseHandler(IStudentRepository students, ICourseRepository courses)
    {
        _students = students;
        _courses = courses;
    }

    public async Task Handle(CompleteCourseCommand request, CancellationToken ct)
    {
        var studentId = new StudentId(request.StudentId);
        var courseId  = new CourseId(request.CourseId);

        var student = await _students.GetByIdAsync(studentId, ct)
                      ?? throw new InvalidOperationException("Student not found.");

        var course = await _courses.GetByIdAsync(courseId, ct)
                     ?? throw new InvalidOperationException("Course not found.");

        student.CompleteCourse(course, DateTime.UtcNow);

        await _students.SaveChangesAsync(ct);
       
    }
}