using LMS.Application.Courses.Commands.CreateCourse;
using LMS.Domain.Entities;
using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Students.Commands.CreateStudent;

public class CreateStudentHandler : IRequestHandler<CreateStudentCommand, CreateStudentResult>
{
    private readonly IStudentRepository _student;

    public CreateStudentHandler(IStudentRepository student) => _student = student;

    public async Task<CreateStudentResult> Handle(CreateStudentCommand request, CancellationToken ct)
    {
        var student = new Student(StudentId.New(), request.Name, request.Email, DateTime.UtcNow);

        await _student.AddAsync(student, ct);
        await _student.SaveChangesAsync(ct);

        return new CreateStudentResult(student.Id.Value, student.Name, student.Email, student.CreatedAtUtc);
    }
}