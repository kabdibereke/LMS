using LMS.Domain.ValueObjects;

namespace LMS.Application.Contracts.Courses;

public sealed class CreateCourseResponse
{
    public CourseId CourseId { get; init; }
    public string Title { get; init; } = null!;
}