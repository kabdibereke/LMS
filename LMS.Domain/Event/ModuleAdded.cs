using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record ModuleAdded(
    Guid CourseId,
    Guid ModuleId,
    string Title,
    int Order
) : DomainEventBase;