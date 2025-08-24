using MediatR;

namespace LMS.Application.Students.Commands.CompleteCourse;

public sealed record CompleteCourseCommand(Guid StudentId, Guid CourseId) : IRequest;