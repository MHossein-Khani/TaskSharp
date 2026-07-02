using FluentAssertions;
using SmartTaskHub.Application.Features.Projetcs.Queries.GetProjects;
using SmartTaskHub.Application.Tests.ApplicationTestTools.Projects;
using SmartTaskHub.Application.Tests.ApplicationTestTools.Users;

namespace SmartTaskHub.Application.Tests.Features.ProjectTests.Queries
{
    public class GetProjectsTests : TestDatabaseBase
    {
        [Fact]
        public async Task Handle_Should_ReturnAllProjects_WhenExist()
        {
            //Arrange
            using var context = CreateContext();

            var handler = new GetProjectQueryHandler(context);

            var owner1 = new UserBuilder().WithEmail("email1").Build();
            var owner2 = new UserBuilder().WithEmail("email2").Build();
            context.Users.AddRange(owner1, owner2);
            await context.SaveChangesAsync();

            var project1 = new ProjectBuilder()
                .WithName("Test project1")
                .WithOwner(owner1)
                .Build();
            var project2 = new ProjectBuilder()
                .WithName("Test project2")
                .WithOwner(owner2)
                .Build();
            context.AddRange(project1, project2);
            await context.SaveChangesAsync();

            var query = new GetProjectsQuery();

            //Act
            var result = await handler.Handle(query, CancellationToken.None);

            //Assert
            result.Should().NotBeEmpty();
            result.Count.Should().Be(2);
            
            var result1 = result[0];
            result1.Name.Should().Be(project1.Name);
            result1.Description.Should().Be(project1.Description);
            result1.Id.Should().Be(project1.Id);

            var result2 = result[1];
            result2.Name.Should().Be(project2.Name);
            result2.Description.Should().Be(project2.Description);
            result2.Id.Should().Be(project2.Id);
        }
    }
}
