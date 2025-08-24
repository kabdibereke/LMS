using LMS.Domain.Entities;
using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using LMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Repositories;

public sealed class StudentRepository : IStudentRepository
{
    private readonly LmsDbContext _db;
    public StudentRepository(LmsDbContext db) => _db = db;

    public Task<Student?> GetByIdAsync(StudentId id, CancellationToken ct = default) =>
        _db.Students
            .Include(s => s.Enrollments) // owned-коллекция загрузится
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Student?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        _db.Students
            .Include(s => s.Enrollments)
            .FirstOrDefaultAsync(s => s.Email == email, ct);

    public Task AddAsync(Student student, CancellationToken ct = default) =>
        _db.Students.AddAsync(student, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _db.SaveChangesAsync(ct);
}