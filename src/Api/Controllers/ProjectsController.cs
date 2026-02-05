using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Projects.Commands;
using Application.Projects.Queries;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] CreateProjectCommand command)
    {
        var project = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetProjectById), new { id = project.Id }, project);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProject(Guid id)
    {
        var result = await _mediator.Send(new DeleteProjectCommand(id));
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetProjectById(Guid id)
    {
        var project = await _mediator.Send(new GetProjectByIdQuery(id));
        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }
}
