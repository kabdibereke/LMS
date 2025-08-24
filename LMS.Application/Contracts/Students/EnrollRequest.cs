using LMS.Domain.ValueObjects;

namespace LMS.Application.Contracts.Students;

public sealed class EnrollRequest
{
    public Guid StudentId { get; init; }
    public Guid CourseId  { get; init; }
}