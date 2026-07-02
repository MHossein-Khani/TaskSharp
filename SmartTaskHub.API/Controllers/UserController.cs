using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartTaskHub.Application.Features.Users.Commands.CreateUser;
using SmartTaskHub.Application.Features.Users.Queries.GetUsers;

namespace SmartTaskHub.API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly ISender _mediator;

        public UserController(ISender mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<int>> Create(
            [FromBody] CreateUserCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpGet]
        public async Task<ActionResult<List<GetUsersDto>>> GetAll()
        {
            return await _mediator.Send(new GetUsersQuery());
        }
    }
}
