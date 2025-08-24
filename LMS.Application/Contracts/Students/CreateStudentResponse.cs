namespace LMS.Application.Contracts.Students;

public class CreateStudentResponse
{
    public Guid StudentId { get; init; }
    public string Name { get; init; } = null!;
    public string Email { get; init; } = null!;
}