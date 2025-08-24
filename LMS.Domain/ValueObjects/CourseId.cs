namespace LMS.Domain.ValueObjects;

public readonly record struct CourseId(Guid Value)
{
    public static CourseId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}