using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record CourseCreated(
    Guid CourseId,
    string Title,
    DateTime CreatedAtUtc
) : DomainEventBase;