namespace SmartTaskHub.UI.Services.Users
{
    public interface IUserHttpService
    {
        Task<int> CreateUserAsync(CreateUserRequest request);
    }

    public record CreateUserRequest(
        string UserName, string Email, string PasswordHash);
}
