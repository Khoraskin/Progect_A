namespace Progect_A.Front.Models;

public sealed class ConferenceDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Level { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public string Format { get; set; } = string.Empty;

    public string? ContactEmail { get; set; }

    public Guid StatusId { get; set; }

    public string StatusName { get; set; } = string.Empty;
}