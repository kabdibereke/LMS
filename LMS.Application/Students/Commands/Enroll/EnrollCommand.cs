using MediatR;

namespace LMS.Application.Students.Commands.Enroll;

public sealed record EnrollCommand(Guid StudentId, Guid CourseId) : IRequest<Guid>;