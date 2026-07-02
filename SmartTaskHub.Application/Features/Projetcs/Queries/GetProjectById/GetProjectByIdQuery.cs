using MediatR;

namespace SmartTaskHub.Application.Features.Projetcs.Queries.GetProjectById
{
    public record GetProjectByIdQuery(int Id) : IRequest<GetProjectByIdDto?>;
}
