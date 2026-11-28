namespace Progect_A.Domain.Model;

public class ConferenceStatus
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<Conference> Conferences { get; set; }
        = new List<Conference>();
}