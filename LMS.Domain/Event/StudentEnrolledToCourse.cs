using LMS.Domain.Common;

namespace LMS.Domain.Event;

public sealed record StudentEnrolledToCourse(
    Guid StudentId,
    Guid CourseId,
    Guid EnrollmentId
) : DomainEventBase;