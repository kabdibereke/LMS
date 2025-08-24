using LMS.Domain.Common;
using LMS.Domain.Enums;
using LMS.Domain.Event;
using LMS.Domain.ValueObjects;

namespace LMS.Domain.Entities;

public sealed class Student : AggregateRoot<StudentId>
{
    private readonly List<Enrollment> _enrollments = new();

    public string Name  { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();

    private Student() { } // EF

    public Student(StudentId id, string name, string email, DateTime nowUtc)
    {
        if (string.IsNullOrWhiteSpace(name))  throw new DomainException("Student name is required.");
        if (string.IsNullOrWhiteSpace(email)) throw new DomainException("Student email is required.");

        Id    = id;
        Name  = name;
        Email = email;
        CreatedAtUtc = nowUtc;
    }

    /// <summary>Записать студента на курс (Active). Поднимает StudentEnrolledToCourse.</summary>
    public Enrollment Enroll(CourseId courseId, DateTime nowUtc)
    {
        if (_enrollments.Any(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active))
            throw new DomainException("Active enrollment already exists for this course.");

        var enrollment = new Enrollment(Guid.NewGuid(), courseId, nowUtc);
        _enrollments.Add(enrollment);

        Raise(new StudentEnrolledToCourse(Id.Value, courseId.Value, enrollment.Id));
        return enrollment;
    }

    /// <summary>Отменить активную запись на курс. Поднимает EnrollmentCancelled.</summary>
    public void CancelEnrollment(CourseId courseId, string reason)
    {
        var enrollment = _enrollments.FirstOrDefault(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Active)
            ?? throw new DomainException("Active enrollment not found.");

        enrollment.Cancel();
        Raise(new EnrollmentCancelled(Id.Value, courseId.Value, enrollment.Id, reason));
    }

    /// <summary>Отметить урок завершённым: в упрощённой модели — только валидируем и поднимаем событие.</summary>
    public void CompleteLesson(Course course, Guid lessonId)
    {
        // проверяем, что есть активная запись на этот курс
        var enrollment = _enrollments.FirstOrDefault(e => e.CourseId == course.Id && e.Status == EnrollmentStatus.Active)
            ?? throw new DomainException("Active enrollment not found for this course.");

        // простая валидация: урок принадлежит курсу
        var lessonExists = course.Modules.Any(m => m.Lessons.Any(l => l.Id == lessonId));
        if (!lessonExists) throw new DomainException("Lesson does not belong to the course.");

        // В упрощённой схеме прогресс не храним — только событие
        Raise(new LessonCompleted(Id.Value, course.Id.Value, enrollment.Id, lessonId));
    }

    /// <summary>Завершить курс (например, когда Application-слой проверил, что все уроки пройдены). Поднимает CourseCompleted.</summary>
    public void CompleteCourse(Course course, DateTime completedAtUtc)
    {
        var enrollment = _enrollments.FirstOrDefault(e => e.CourseId == course.Id && e.Status == EnrollmentStatus.Active)
            ?? throw new DomainException("Active enrollment not found for this course.");

        enrollment.MarkCompleted();
        Raise(new CourseCompleted(Id.Value, course.Id.Value, enrollment.Id, completedAtUtc));
    }
}