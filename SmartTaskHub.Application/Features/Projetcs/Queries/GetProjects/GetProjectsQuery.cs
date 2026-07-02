using MediatR;

namespace SmartTaskHub.Application.Features.Projetcs.Queries.GetProjects
{
    public record GetProjectsQuery : IRequest<List<GetProjectsDto>>;
}
