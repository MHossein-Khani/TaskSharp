using MediatR;
using Microsoft.EntityFrameworkCore;
using SmartTaskHub.Application.Common.Interfaces;

namespace SmartTaskHub.Application.Features.Users.Queries.GetUsers
{
    public class GetUsersQueryHandler :
        IRequestHandler<GetUsersQuery, List<GetUsersDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetUsersQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GetUsersDto>> Handle(
            GetUsersQuery request, 
            CancellationToken cancellationToken)
        {
            return await _context.Users
                .AsNoTracking()
                .Select(u => new GetUsersDto
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    PasswordHash = u.PasswordHash
                }).ToListAsync(cancellationToken);
        }
    }
}
