using LMS.Domain.Common;
using System.Text.RegularExpressions;

namespace LMS.Domain.ValueObjects;

public sealed record EmailAddress
{
    private static readonly Regex Pattern =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public string Value { get; }

    private EmailAddress(string value) => Value = value;

    public static EmailAddress Create(string input)
    {
        if (!Pattern.IsMatch(input))
            throw new DomainException("Invalid email format.");
        return new EmailAddress(input);
    }

    public override string ToString() => Value;
}