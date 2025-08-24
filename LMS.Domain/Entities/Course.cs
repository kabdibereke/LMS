using System.Reflection;
using LMS.Domain.Common;
using LMS.Domain.Event;
using LMS.Domain.ValueObjects;

namespace LMS.Domain.Entities;

public sealed class Course : AggregateRoot<CourseId>
{
    private readonly List<Module> _modules = new();

    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public bool Published { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<Module> Modules => _modules.AsReadOnly();

    private Course() { }

    public static Course Create(CourseId id, string title, string description,DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");

        var course = new Course
        {
            Id = id,
            Title = title,
            Description = description,
            Published = false,
            CreatedAtUtc = nowUtc
        };

        course.Raise(new CourseCreated(id.Value, title,nowUtc));
        return course;
    }

    public void Publish()
    {
        if (Published) throw new DomainException("Course already published.");
        Published = true;
        Raise(new CoursePublished(Id.Value));
    }

    public Module AddModule(string title, int order)
    {
        if (_modules.Any(m => m.Order == order))
            throw new DomainException("Module order must be unique within the course.");

        var module = new Module(Guid.NewGuid(), title, order);
        _modules.Add(module);
        Raise(new ModuleAdded(Id.Value, module.Id, title, order));
        return module;
    }

    public Lesson AddLesson(Guid moduleId, string title, string contentRef, int order)
    {
        var module = _modules.FirstOrDefault(m => m.Id == moduleId)
                     ?? throw new DomainException("Module not found.");

        var lesson = module.AddLesson(title, contentRef, order, Id.Value);
        Raise(new LessonAdded(Id.Value, module.Id, lesson.Id, title, order));
        return lesson;
    }

    public IEnumerable<Guid> GetAllLessonIds() =>
        Modules.SelectMany(m => m.Lessons.Select(l => l.Id));
}