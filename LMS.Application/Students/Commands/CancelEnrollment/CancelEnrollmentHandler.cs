using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Students.Commands.CancelEnrollment;

public sealed class CancelEnrollmentHandler : IRequestHandler<CancelEnrollmentCommand>
{
    private readonly IStudentRepository _students;

    public CancelEnrollmentHandler(IStudentRepository students) => _students = students;

    public async Task Handle(CancelEnrollmentCommand request, CancellationToken ct)
    {
        var studentId = new StudentId(request.StudentId);
        var courseId  = new CourseId(request.CourseId);

        var student = await _students.GetByIdAsync(studentId, ct)
                      ?? throw new InvalidOperationException("Student not found.");

        
        student.CancelEnrollment(courseId, request.Reason ?? string.Empty);

        await _students.SaveChangesAsync(ct);

    }
}