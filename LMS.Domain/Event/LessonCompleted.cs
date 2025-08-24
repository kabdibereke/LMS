using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record LessonCompleted(
    Guid StudentId,
    Guid CourseId,
    Guid EnrollmentId,
    Guid LessonId
) : DomainEventBase;
