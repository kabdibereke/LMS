using MediatR;

namespace LMS.Application.Courses.Queries.GetCourseById;

public sealed record GetCourseByIdQuery(Guid CourseId) : IRequest<CourseDto?>;

