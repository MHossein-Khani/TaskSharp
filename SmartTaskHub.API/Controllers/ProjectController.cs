using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartTaskHub.Application.Features.Projetcs.Commands.CreateProject;
using SmartTaskHub.Application.Features.Projetcs.Queries.GetProjectById;
using SmartTaskHub.Application.Features.Projetcs.Queries.GetProjects;

namespace SmartTaskHub.API.Controllers
{
    [ApiController]
    [Route("api/projects")]
    public class ProjectController : ControllerBase
    {
        private readonly ISender _mediator;

        public ProjectController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreateProjectCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpGet]
        public async Task<ActionResult<List<GetProjectsDto>>> GetAll()
        {
            return await _mediator.Send(new GetProjectsQuery());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetProjectByIdDto?>> GetById(
            [FromQuery] int id)
        {
            var project = await _mediator.Send(new GetProjectByIdQuery(id));

            if(project is null)
            {
                return NotFound();
            }

            return Ok(project);
        }
    }
}
