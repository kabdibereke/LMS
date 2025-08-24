using LMS.Domain.Entities;
using LMS.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Infrastructure.Persistence.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> e)
    {
        e.ToTable("Courses");
        e.HasKey(x => x.Id);

        e.Property(x => x.Id)
            .HasConversion(v => v.Value, v => new CourseId(v))
            .ValueGeneratedNever();

        e.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        e.Property(x => x.Description)
            .HasMaxLength(2000);

        e.Property(x => x.Published)
            .IsRequired();

        // Modules (owned коллекция внутри Course)
        e.OwnsMany(x => x.Modules, m =>
        {
            m.ToTable("CourseModules");
            m.WithOwner().HasForeignKey("CourseId");

            m.HasKey(x => x.Id);
            m.Property(x => x.Id)
                .ValueGeneratedNever();

            m.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            m.Property(x => x.Order)
                .IsRequired();

            // Индекс уникальности порядка модулей в рамках курса
            m.HasIndex("CourseId", nameof(Module.Order)).IsUnique();

            // Lessons (owned коллекция внутри Module)
            m.OwnsMany(x => x.Lessons, l =>
            {
                l.ToTable("CourseLessons");
                l.WithOwner().HasForeignKey("ModuleId");

                l.HasKey(x => x.Id);
                l.Property(x => x.Id)
                    .ValueGeneratedNever();

                l.Property(x => x.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                l.Property(x => x.ContentRef)
                    .IsRequired()
                    .HasMaxLength(2000);

                l.Property(x => x.Order)
                    .IsRequired();

                // Уникальность порядка уроков внутри модуля
                l.HasIndex("ModuleId", nameof(Lesson.Order)).IsUnique();
            });
        });
    }
}