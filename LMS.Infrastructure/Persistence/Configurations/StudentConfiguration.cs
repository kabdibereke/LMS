using LMS.Domain.Entities;
using LMS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace LMS.Infrastructure.Persistence.Configurations;

public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> e)
    {
        e.ToTable("Students");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id)
            .HasConversion(v => v.Value, v => new StudentId(v))
            .ValueGeneratedNever();

        e.Property(x => x.Name).IsRequired().HasMaxLength(200);
        e.Property(x => x.Email).IsRequired().HasMaxLength(320);

        // Включаем доступ к приватному полю _enrollments
        e.Navigation(x => x.Enrollments)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // Enrollments как owned-коллекция (ТАБЛИЦА Enrollments создастся автоматически)
        e.OwnsMany(x => x.Enrollments, en =>
        {
            en.ToTable("Enrollments");
            en.WithOwner().HasForeignKey("StudentId");

            en.HasKey(x => x.Id);
            en.Property(x => x.Id).ValueGeneratedNever();

            // CourseId (record struct) ↔ Guid
            en.Property(x => x.CourseId)
                .HasConversion(v => v.Value, v => new CourseId(v))
                .IsRequired();

            // Enum как int
            en.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            en.Property(x => x.EnrolledAtUtc).IsRequired();

            // Таймстемпы nullable
            en.Property(x => x.CompletedAtUtc);
            en.Property(x => x.CancelledAtUtc);

            // Индексы
            en.HasIndex("StudentId", nameof(Enrollment.CourseId));
            en.HasIndex(nameof(Enrollment.Status));
        });
    }
}
