using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Courses.Commands.AddModule;


public sealed class AddModuleHandler : IRequestHandler<AddModuleCommand>
{
    private readonly ICourseRepository _courses;

    public AddModuleHandler(ICourseRepository courses) => _courses = courses;

    public async Task Handle(AddModuleCommand request, CancellationToken ct)
    {
        var id = new CourseId(request.CourseId);
        var course = await _courses.GetByIdAsync(id, ct) 
                     ?? throw new InvalidOperationException("Course not found.");

        course.AddModule(request.Title, request.Order);

        await _courses.SaveChangesAsync(ct);
    }
}