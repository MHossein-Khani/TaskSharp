using MediatR;
using Microsoft.EntityFrameworkCore;
using SmartTaskHub.Application.Common.Interfaces;

namespace SmartTaskHub.Application.Features.Projetcs.Queries.GetProjects
{
    public class GetProjectQueryHandler :
        IRequestHandler<GetProjectsQuery, List<GetProjectsDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetProjectQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GetProjectsDto>> Handle(
            GetProjectsQuery request, 
            CancellationToken cancellationToken)
        {
            return await _context.Projects
                .AsNoTracking()
                .Select(p => new GetProjectsDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                })
                .ToListAsync();
        }
    }
}
