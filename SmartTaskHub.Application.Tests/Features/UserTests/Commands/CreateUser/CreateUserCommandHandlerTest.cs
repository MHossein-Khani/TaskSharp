using FluentAssertions;
using SmartTaskHub.Application.Features.Users.Commands.CreateUser;

namespace SmartTaskHub.Application.Tests.Features.UserTests.Commands.CreateUser
{
    public class CreateUserCommandHandlerTest : TestDatabaseBase
    {
        [Fact]
        public async Task Handle_Should_CreateUserSuccessfully()
        {
            //Arrange
            using var context = CreateContext();
            var handler = new CreateUserCommandHandler(context);
            var command = new CreateUserCommand
            {
                UserName = "TestUser",
                Email = "Test@email",
                PasswordHash = "TestPasswordHash"
            };

            // Act
            var userId =
                await handler.Handle(command, CancellationToken.None);

            //Assert
            var expectedUser = await context.Users.FindAsync(userId);

            expectedUser.Should().NotBeNull();
            expectedUser.UserName.Should().Be(command.UserName);
            expectedUser.Email.Should().Be(command.Email);
            expectedUser.PasswordHash.Should().Be(command.PasswordHash);
        }
    }
}
