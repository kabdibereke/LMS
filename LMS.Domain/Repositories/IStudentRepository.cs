using LMS.Domain.Entities;
using LMS.Domain.ValueObjects;

namespace LMS.Domain.Repositories;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(StudentId id, CancellationToken ct = default);
    Task<Student?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(Student student, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}