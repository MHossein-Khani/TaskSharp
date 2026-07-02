using MediatR;

namespace SmartTaskHub.Application.Features.Users.Commands.CreateUser
{
    public record CreateUserCommand : IRequest<int>
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
