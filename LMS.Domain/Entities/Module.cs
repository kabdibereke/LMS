using LMS.Domain.Common;

namespace LMS.Domain.Entities;

public sealed class Module : Entity<Guid>
{
    private readonly List<Lesson> _lessons = new();

    public string Title { get; private set; } = null!;
    public int Order { get; private set; }
    public IReadOnlyCollection<Lesson> Lessons => _lessons.AsReadOnly();

    internal Module(Guid id, string title, int order)
    {
        Id = id;
        Title = string.IsNullOrWhiteSpace(title) ? throw new DomainException("Module title is required.") : title;
        Order = order;
    }

    internal Lesson AddLesson(string title, string contentRef, int order, Guid courseId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Lesson title is required.");

        if (_lessons.Any(l => l.Order == order))
            throw new DomainException("Lesson order must be unique within the module.");

        var lesson = new Lesson(Guid.NewGuid(), title, contentRef, order);
        _lessons.Add(lesson);

        // Событие поднимается на уровне Course.AggregateRoot — см. Course.AddLesson(...)
        return lesson;
    }
}