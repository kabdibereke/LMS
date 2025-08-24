using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record CourseCompleted(
    Guid StudentId,
    Guid CourseId,
    Guid EnrollmentId,
    DateTime CompletedAtUtc
) : DomainEventBase;
