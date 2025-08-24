using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Students.Commands.CompleteLesson;

public sealed class CompleteLessonHandler : IRequestHandler<CompleteLessonCommand>
{
    private readonly IStudentRepository _students;
    private readonly ICourseRepository _courses;

    public CompleteLessonHandler(IStudentRepository students, ICourseRepository courses)
    {
        _students = students;
        _courses = courses;
    }

    public async Task Handle(CompleteLessonCommand request, CancellationToken ct)
    {
        var studentId = new StudentId(request.StudentId);
        var courseId  = new CourseId(request.CourseId);

        var student = await _students.GetByIdAsync(studentId, ct)
                      ?? throw new InvalidOperationException("Student not found.");

        var course = await _courses.GetByIdAsync(courseId, ct)
                     ?? throw new InvalidOperationException("Course not found.");

        student.CompleteLesson(course, request.LessonId);

        await _students.SaveChangesAsync(ct);
    
    }
}