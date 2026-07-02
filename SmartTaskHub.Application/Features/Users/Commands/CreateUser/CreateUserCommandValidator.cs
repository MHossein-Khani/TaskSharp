using FluentValidation;

namespace SmartTaskHub.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommandValidator :
        AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(v => v.UserName)
                .NotEmpty()
                .WithMessage("UserNameIsRequired");

            RuleFor(v => v.Email)
                .NotEmpty()
                .WithMessage("EmailIsRequired");

            RuleFor(v => v.PasswordHash)
                .NotEmpty()
                .WithMessage("PasswordIsRequired");
        }

    }
}
