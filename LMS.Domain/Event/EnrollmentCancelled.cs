using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record EnrollmentCancelled(
    Guid StudentId,
    Guid CourseId,
    Guid EnrollmentId,
    string Reason
) : DomainEventBase;
