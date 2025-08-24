
using AutoMapper;
using LMS.Application.Contracts.Courses;
using LMS.Application.Contracts.Students;
using LMS.Application.Courses.Commands.CreateCourse;
using LMS.Application.Students.Commands.CancelEnrollment;
using LMS.Application.Students.Commands.CompleteCourse;
using LMS.Application.Students.Commands.CompleteLesson;
using LMS.Application.Students.Commands.CreateStudent;
using LMS.Application.Students.Commands.Enroll;
using LMS.Application.Students.Queries.GetStudentById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public StudentsController(IMediator mediator,IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>Создать нового студента</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentCommand request, CancellationToken ct)
    {
        var cmd = _mapper.Map<CreateStudentCommand>(request);
        var result = await _mediator.Send(cmd, ct);
        var response = _mapper.Map<CreateStudentResponse>(result);

        return CreatedAtAction(nameof(GetById), new { id = response.StudentId }, response);
    }
    
    
    
    /// <summary>Записать студента на курс</summary>
    [HttpPost("{studentId:guid}/enroll")]
    public async Task<IActionResult> Enroll(Guid studentId, [FromBody] EnrollCommand body, CancellationToken ct)
    {
        var cmd = body with { StudentId = studentId };
        var enrollmentId = await _mediator.Send(cmd, ct);
        return Ok(new { EnrollmentId = enrollmentId });
    }

    /// <summary>Отменить запись студента на курс</summary>
    [HttpPost("{studentId:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid studentId, [FromBody] CancelEnrollmentCommand body, CancellationToken ct)
    {
        var cmd = body with { StudentId = studentId };
        await _mediator.Send(cmd, ct);
        return NoContent();
    }

    /// <summary>Отметить урок завершённым</summary>
    [HttpPost("{studentId:guid}/completeLesson")]
    public async Task<IActionResult> CompleteLesson(Guid studentId, [FromBody] CompleteLessonCommand body, CancellationToken ct)
    {
        var cmd = body with { StudentId = studentId };
        await _mediator.Send(cmd, ct);
        return NoContent();
    }

   
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _mediator.Send(new GetStudentByIdQuery(id), ct);
        return dto is null ? NotFound() : Ok(dto);
    }
    
   
}