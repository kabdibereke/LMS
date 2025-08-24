using LMS.Domain.Common;

namespace LMS.Domain.ValueObjects;

public sealed record Progress
{
    public int Percentage { get; }

    private Progress(int percentage) => Percentage = percentage;

    public static Progress Create(int value)
    {
        if (value is < 0 or > 100)
            throw new DomainException("Progress must be 0–100%.");
        return new Progress(value);
    }

    public static Progress Zero => new(0);
}