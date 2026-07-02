namespace SmartTaskHub.Application.Features.Projetcs.Queries.GetProjects
{
    public record GetProjectsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
