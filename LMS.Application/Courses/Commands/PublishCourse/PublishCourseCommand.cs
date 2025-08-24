using MediatR;

namespace LMS.Application.Courses.Commands.PublishCourse;

public sealed record PublishCourseCommand(Guid CourseId) : IRequest;