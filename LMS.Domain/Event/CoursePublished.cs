using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record CoursePublished(
    Guid CourseId
) : DomainEventBase;