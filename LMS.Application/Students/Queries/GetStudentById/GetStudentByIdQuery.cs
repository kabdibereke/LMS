using MediatR;

namespace LMS.Application.Students.Queries.GetStudentById;

public sealed record GetStudentByIdQuery(Guid StudentId) : IRequest<StudentDto?>;