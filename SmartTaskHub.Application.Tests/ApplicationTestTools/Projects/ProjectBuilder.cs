using SmartTaskHub.Domain.Entities;

namespace SmartTaskHub.Application.Tests.ApplicationTestTools.Projects
{
    public class ProjectBuilder
    {
        private string _name = "testName";
        private string? _description = null;
        private User? _owner;

        public ProjectBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public ProjectBuilder WithDescription(string description)
        {
            _description = description;
            return this;
        }

        public ProjectBuilder WithOwner(User user)
        {
            _owner = user;
            return this;
        }

        public Project Build()
        {
            if (_owner == null)
                throw new InvalidOperationException(
                    "Project must have an owner");

            return new Project(_name, _owner.Id, _description);
        }
    }
}
