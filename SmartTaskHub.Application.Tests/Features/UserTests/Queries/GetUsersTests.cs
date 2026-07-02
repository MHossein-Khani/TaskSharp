using FluentAssertions;
using SmartTaskHub.Application.Features.Users.Queries.GetUsers;
using SmartTaskHub.Application.Tests.ApplicationTestTools.Users;

namespace SmartTaskHub.Application.Tests.Features.UserTests.Queries
{
    public class GetUsersTests : TestDatabaseBase
    {
        private readonly GetUsersQueryHandler _handler;
        private readonly GetUsersQuery _request;
         public GetUsersTests()
        {
            _handler = new GetUsersQueryHandler(CreateContext());
            _request = new GetUsersQuery();
        }

        [Fact]
        public async Task Handle_Should_Return_AllUsers_WhenExist()
        {
            //Arrange
            using var context = CreateContext();

            var firstUser = new UserBuilder()
                .WithUserName("first username")
                .WithEmail("firstEmail@test")
                .WithPasswordHash("firstpassword123")
                .Build();
            var secondUser = new UserBuilder()
                .WithUserName("second username")
                .WithEmail("secondEmail@test")
                .WithPasswordHash("secondpassword123")
                .Build();
            context.Users.AddRange(firstUser, secondUser);
            await context.SaveChangesAsync();

            // Act
            var result = await _handler.Handle(_request, CancellationToken.None);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Count().Should().Be(2);

            result.Should().Contain(
                u => u.UserName == firstUser.UserName &&
                u.Email == firstUser.Email &&
                u.PasswordHash == firstUser.PasswordHash);
            result.Should().Contain(
                u => u.UserName == secondUser.UserName &&
                u.Email == secondUser.Email &&
                u.PasswordHash == secondUser.PasswordHash);
        }

        [Fact]
        public async Task Hanlde_Should_Return_Null_When_NoUsersExist()
        {
            //Arrange
            using var context = CreateContext();
            // Act
            var result = await _handler.Handle(_request, CancellationToken.None);
            // Assert
            result.Should().BeEmpty();
        }
    }
}
