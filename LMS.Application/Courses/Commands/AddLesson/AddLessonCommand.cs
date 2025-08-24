using MediatR;

namespace LMS.Application.Courses.Commands.AddLesson;

public sealed record AddLessonCommand(
    Guid CourseId,
    Guid ModuleId,
    string Title,
    string ContentRef,
    int Order) : IRequest;