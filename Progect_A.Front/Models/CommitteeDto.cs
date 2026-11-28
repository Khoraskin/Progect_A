namespace Progect_A.Front.Models;

public sealed class CommitteeDto
{
    public Guid Id { get; set; }

    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid ConferenceId { get; set; }
}

public sealed class ConferenceOptionDto
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Title { get; set; }

    public string DisplayName => Name ?? Title ?? Id.ToString();
}