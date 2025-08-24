using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record LessonAdded(
    Guid CourseId,
    Guid ModuleId,
    Guid LessonId,
    string Title,
    int Order
) : DomainEventBase;