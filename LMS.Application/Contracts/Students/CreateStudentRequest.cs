namespace LMS.Application.Contracts.Students;

public class CreateStudentRequest
{
    public string Name { get; init; } = null!;
    public string Email { get; init; } = null!;
}