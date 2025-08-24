using LMS.Domain.Entities;
using LMS.Domain.ValueObjects;

namespace LMS.Domain.Repositories;

public interface ICourseRepository
{
    Task<Course?> GetByIdAsync(CourseId id, CancellationToken ct = default);
    Task AddAsync(Course course, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default); 
}