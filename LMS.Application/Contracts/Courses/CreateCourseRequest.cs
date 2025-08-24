namespace LMS.Application.Contracts.Courses;

public sealed class CreateCourseRequest
{
    public string Title { get; init; } = null!;
    public string? Description { get; init; }
}