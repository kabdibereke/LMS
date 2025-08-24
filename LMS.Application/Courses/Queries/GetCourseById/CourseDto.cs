namespace LMS.Application.Courses.Queries.GetCourseById;

public sealed class CourseDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string? Description { get; init; }
    public bool Published { get; init; }
    public IReadOnlyCollection<ModuleDto> Modules { get; init; } = new List<ModuleDto>();
}

public sealed class ModuleDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public int Order { get; init; }
    public IReadOnlyCollection<LessonDto> Lessons { get; init; } = new List<LessonDto>();
}

public sealed class LessonDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string ContentRef { get; init; } = null!;
    public int Order { get; init; }
}