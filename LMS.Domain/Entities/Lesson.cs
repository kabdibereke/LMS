using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public sealed class Lesson : Entity<Guid>
{
    public string Title { get; private set; } = null!;
    public string ContentRef { get; private set; } = null!; 
    public int Order { get; private set; }

    internal Lesson(Guid id, string title, string contentRef, int order)
    {
        Id = id;
        Title = string.IsNullOrWhiteSpace(title) ? throw new DomainException("Lesson title is required.") : title;
        ContentRef = string.IsNullOrWhiteSpace(contentRef) ? throw new DomainException("Lesson content is required.") : contentRef;
        Order = order;
    }
}