using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Students.Commands.Enroll;

public sealed class EnrollHandler : IRequestHandler<EnrollCommand, Guid>
{
    private readonly IStudentRepository _students;
    private readonly ICourseRepository _courses;

    public EnrollHandler(IStudentRepository students, ICourseRepository courses)
    {
        _students = students;
        _courses = courses;
    }

    public async Task<Guid> Handle(EnrollCommand request, CancellationToken ct)
    {
        var studentId = new StudentId(request.StudentId);
        var courseId  = new CourseId(request.CourseId);

        var student = await _students.GetByIdAsync(studentId, ct)
                      ?? throw new InvalidOperationException("Student not found.");

        var enrollment = student.Enroll(courseId, DateTime.UtcNow);

        await _students.SaveChangesAsync(ct);
        return enrollment.Id;
    }
}