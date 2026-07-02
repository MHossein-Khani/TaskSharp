using SmartTaskHub.Domain.Entities;

namespace SmartTaskHub.Application.Tests.ApplicationTestTools.Users
{
    public class UserBuilder
    {
        private string _userName = "test userName";
        private string _email = "test email";
        private string _passwordHash = "test passwordHash";

        public UserBuilder WithUserName(string userName)
        {
            _userName = userName;
            return this;
        }

        public UserBuilder WithEmail(string email)
        {
            _email = email;
            return this;
        }

        public UserBuilder WithPasswordHash(string passwordHash)
        {
            _passwordHash = passwordHash;
            return this;
        }

        public User Build()
        {
            return new User(_userName, _email, _passwordHash);
        }
    }
}
