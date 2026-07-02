namespace SmartTaskHub.Application.Features.Projetcs.Queries.GetProjectById
{
    public record GetProjectByIdDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
