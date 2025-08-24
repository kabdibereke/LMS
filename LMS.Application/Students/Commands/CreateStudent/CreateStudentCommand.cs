using MediatR;

namespace LMS.Application.Students.Commands.CreateStudent;

public sealed record CreateStudentCommand(string Name, string Email) 
    : IRequest<CreateStudentResult>;

public sealed record CreateStudentResult(Guid StudentId, string Name, string Email, DateTime CreatedAtUtc);