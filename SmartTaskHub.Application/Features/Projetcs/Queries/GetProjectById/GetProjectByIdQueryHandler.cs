using MediatR;
using Microsoft.EntityFrameworkCore;
using SmartTaskHub.Application.Common.Interfaces;

namespace SmartTaskHub.Application.Features.Projetcs.Queries.GetProjectById
{
    public class GetProjectByIdQueryHandler :
        IRequestHandler<GetProjectByIdQuery, GetProjectByIdDto?>
    {
        private readonly IApplicationDbContext _context;

        public GetProjectByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<GetProjectByIdDto?> Handle(
            GetProjectByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Projects
                .AsNoTracking()
                .Where(p => p.Id == request.Id)
                .Select(p => new GetProjectByIdDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description
                })
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
