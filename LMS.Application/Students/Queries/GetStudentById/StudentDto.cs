namespace LMS.Application.Students.Queries.GetStudentById;

public sealed class StudentDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string? Email { get; init; }
   
}
