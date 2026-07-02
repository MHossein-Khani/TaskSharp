using MediatR;

namespace SmartTaskHub.Application.Features.Users.Queries.GetUsers
{
    public record GetUsersQuery : IRequest<List<GetUsersDto>>;
}
