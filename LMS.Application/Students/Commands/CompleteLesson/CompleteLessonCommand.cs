using MediatR;

namespace LMS.Application.Students.Commands.CompleteLesson;

public sealed record CompleteLessonCommand(Guid StudentId, Guid CourseId, Guid LessonId) : IRequest;
