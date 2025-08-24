using MediatR;

namespace LMS.Application.Courses.Commands.CreateCourse;

public sealed record CreateCourseCommand(string Title, string? Description)
    : IRequest<CreateCourseResult>;

public sealed record CreateCourseResult(Guid CourseId, string Title, DateTime CreatedAtUtc);