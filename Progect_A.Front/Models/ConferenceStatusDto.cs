namespace Progect_A.Front.Models;

public sealed class ConferenceStatusDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}