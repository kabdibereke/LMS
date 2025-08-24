using AutoMapper;
using LMS.Application.Contracts.Courses;
using LMS.Application.Courses.Commands.AddLesson;
using LMS.Application.Courses.Commands.AddModule;
using LMS.Application.Courses.Commands.CreateCourse;
using LMS.Application.Courses.Queries.GetCourseById;
using LMS.Application.Courses.Commands.PublishCourse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public CoursesController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>Создать новый курс</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCourseRequest request, CancellationToken ct)
    {
        var cmd = _mapper.Map<CreateCourseCommand>(request);
        var result = await _mediator.Send(cmd, ct);
        var response = _mapper.Map<CreateCourseResponse>(result);

        return CreatedAtAction(nameof(GetById), new { id = response.CourseId }, response);
    }

    /// <summary>Добавить модуль в курс</summary>
    [HttpPost("{courseId:guid}/modules")]
    public async Task<IActionResult> AddModule(Guid courseId, [FromBody] AddModuleCommand body, CancellationToken ct)
    {
        var cmd = body with { CourseId = courseId };
        await _mediator.Send(cmd, ct);
        return NoContent();
    }

    /// <summary>Добавить урок в модуль</summary>
    [HttpPost("{courseId:guid}/modules/{moduleId:guid}/lessons")]
    public async Task<IActionResult> AddLesson(Guid courseId, Guid moduleId, [FromBody] AddLessonCommand body, CancellationToken ct)
    {
        var cmd = body with { CourseId = courseId, ModuleId = moduleId };
        await _mediator.Send(cmd, ct);
        return NoContent();
    }

    /// <summary>Опубликовать курс</summary>
    [HttpPost("{courseId:guid}/publish")]
    public async Task<IActionResult> Publish(Guid courseId, CancellationToken ct)
    {
        await _mediator.Send(new PublishCourseCommand(courseId), ct);
        return NoContent();
    }

    /// <summary>Получить курс по Id</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var dto = await _mediator.Send(new GetCourseByIdQuery(id), ct);
        return dto is null ? NotFound() : Ok(dto);
    }
}