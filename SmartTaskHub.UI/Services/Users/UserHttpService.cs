
namespace SmartTaskHub.UI.Services.Users
{
    public class UserHttpService : IUserHttpService
    {
        private readonly HttpClient _httpClient;

        public UserHttpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<int> CreateUserAsync(
            CreateUserRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/users",
                request);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<int>();
        }
    }
}
