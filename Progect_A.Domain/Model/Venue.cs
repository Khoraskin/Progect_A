namespace Progect_A.Domain.Model;

public class Venue
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? Address { get; set; }

    public string? Room { get; set; }

    public string? OnlineUrl { get; set; }

    public ICollection<Conference> Conferences { get; set; }
        = new List<Conference>();
}