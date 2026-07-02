using FluentValidation.TestHelper;
using SmartTaskHub.Application.Features.Users.Commands.CreateUser;

namespace SmartTaskHub.Application.Tests.Features.UserTests.Commands.CreateUser
{
    public class CreateUserCommandValidatorTests
    {
        private readonly CreateUserCommandValidator _validator;
        public CreateUserCommandValidatorTests()
        {
            _validator = new CreateUserCommandValidator();
        }

        [Fact]
        public void Validate_Should_ReturnError_When_UserNameIsEmpty()
        {
            // Arrange
            var command = new CreateUserCommand
            {
                UserName = "",
                Email = "Test@email",
                PasswordHash = "Password123"
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(c => c.UserName)
                .WithErrorMessage("UserNameIsRequired");
        }
    }
}
