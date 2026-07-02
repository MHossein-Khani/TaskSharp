using FluentAssertions;
using SmartTaskHub.Application.Features.Projetcs.Commands.CreateProject;
using SmartTaskHub.Application.Tests.ApplicationTestTools.Users;

namespace SmartTaskHub.Application.Tests.Features.ProjectTests.Commands.CreateProject
{
    public class CreateProjectCommandHandlerTests : TestDatabaseBase
    {
        [Fact]
        public async Task Handle_Should_CreateProjectSuccessfully()
        {
            //Arrange
            using var context = CreateContext();

            var handler = new CreateProjectCommandHandler(context);

            var user = new UserBuilder().Build();
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var command = new CreateProjectCommand
            {
                Name = "Test name",
                Description = "Test Description",
                OwnerId = user.Id,
            };

            //Act
            var projectId =
                await handler.Handle(command, CancellationToken.None);

            //Assert
            var expectedProject = await context.Projects.FindAsync(projectId);

            expectedProject.Should().NotBeNull();
            expectedProject.Name.Should().Be(command.Name);
            expectedProject.Description.Should().Be(command.Description);
            expectedProject.OwnerId.Should().Be(command.OwnerId);
        }
    }
}
