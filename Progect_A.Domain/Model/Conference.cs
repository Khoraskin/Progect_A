namespace Progect_A.Domain.Model;

public class Conference
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Level { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    public string Format { get; set; } = string.Empty;

    public string? ContactEmail { get; set; }

    public Guid StatusId { get; set; }

    public ConferenceStatus Status { get; set; } = null!;

    public ICollection<Venue> Venues { get; set; }
        = new List<Venue>();

    public ICollection<Committee> Committees { get; set; }
        = new List<Committee>();
}