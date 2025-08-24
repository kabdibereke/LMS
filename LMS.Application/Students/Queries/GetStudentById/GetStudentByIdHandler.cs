using AutoMapper;
using LMS.Domain.Repositories;
using LMS.Domain.ValueObjects;
using MediatR;

namespace LMS.Application.Students.Queries.GetStudentById;

public sealed class GetStudentByIdHandler 
    : IRequestHandler<GetStudentByIdQuery, StudentDto?>
{
    private readonly IStudentRepository _students;
    private readonly IMapper _mapper;

    public GetStudentByIdHandler(IStudentRepository students, IMapper mapper)
    {
        _students = students;
        _mapper = mapper;
    }

    public async Task<StudentDto?> Handle(GetStudentByIdQuery request, CancellationToken ct)
    {
        var student = await _students.GetByIdAsync(new StudentId(request.StudentId), ct);
        return student is null ? null : _mapper.Map<StudentDto>(student);
    }
}