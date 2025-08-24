using MediatR;

namespace LMS.Application.Students.Commands.CancelEnrollment;

public sealed record CancelEnrollmentCommand(Guid StudentId, Guid CourseId, string? Reason = null) : IRequest;
