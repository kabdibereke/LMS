using LMS.Domain.Entities;
using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using LMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public sealed class CourseRepository : ICourseRepository
{
    private readonly LmsDbContext _db;
    public CourseRepository(LmsDbContext db) => _db = db;

    public Task<Course?> GetByIdAsync(CourseId id, CancellationToken ct = default) =>
        _db.Courses
            .Include(c => c.Modules)
            .ThenInclude(m => m.Lessons)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task AddAsync(Course course, CancellationToken ct = default) =>
        _db.Courses.AddAsync(course, ct).AsTask();
    

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}