using FluentAssertions;
using SmartTaskHub.Application.Features.Projetcs.Queries.GetProjectById;
using SmartTaskHub.Application.Tests.ApplicationTestTools.Projects;
using SmartTaskHub.Application.Tests.ApplicationTestTools.Users;

namespace SmartTaskHub.Application.Tests.Features.ProjectTests.Queries
{
    public class GetProjectByIdTests : TestDatabaseBase
    {
        [Fact]
        public async Task Handle_ShouldReturnProject_WhenIdExists()
        {
            //Arrange
            using var context = CreateContext();

            var user = new UserBuilder()
            .WithUserName("test name")
            .WithEmail("test@email.com")
            .Build();
            context.Users.Add(user);
           await context.SaveChangesAsync();

            var project = new ProjectBuilder()
                .WithName("test project name")
                .WithOwner(user)
                .Build();
            context.Projects.Add(project);
            await context.SaveChangesAsync();

            var handler = new GetProjectByIdQueryHandler(context);
            var query = new GetProjectByIdQuery(project.Id);

            //Act
            var result = await handler.Handle(query, CancellationToken.None);

            //Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(project.Name);
            result.Description.Should().Be(project.Description);
            result.Id.Should().Be(project.Id);
        }
    }
}
