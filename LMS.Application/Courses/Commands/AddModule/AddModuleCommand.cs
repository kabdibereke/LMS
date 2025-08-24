using MediatR;

namespace LMS.Application.Courses.Commands.AddModule;

public sealed record AddModuleCommand(Guid CourseId, string Title, int Order) : IRequest;