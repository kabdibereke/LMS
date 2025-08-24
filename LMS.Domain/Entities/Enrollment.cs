using LMS.Domain.Common;
using LMS.Domain.Enums;
using LMS.Domain.ValueObjects;

namespace LMS.Domain.Entities;

public sealed class Enrollment : Entity<Guid>
{
    public CourseId CourseId { get; private set; }
    public EnrollmentStatus Status { get; private set; }
    public DateTime EnrolledAtUtc { get; private set; }

    public DateTime? CompletedAtUtc { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }

    private Enrollment() { } // для EF

    public Enrollment(Guid id, CourseId courseId, DateTime enrolledAtUtc)
    {
        if (courseId.Value == Guid.Empty)
            throw new DomainException("CourseId is required.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        CourseId = courseId;
        EnrolledAtUtc = enrolledAtUtc;
        Status = EnrollmentStatus.Active;
    }

    public bool IsActive => Status == EnrollmentStatus.Active;

    public void MarkCompleted()
    {
        if (!IsActive)
            throw new DomainException("Only active enrollment can be completed.");

        Status = EnrollmentStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (!IsActive)
            throw new DomainException("Only active enrollment can be cancelled.");

        Status = EnrollmentStatus.Cancelled;
        CancelledAtUtc = DateTime.UtcNow;
    }
}