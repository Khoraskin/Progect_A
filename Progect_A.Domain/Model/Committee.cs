namespace Progect_A.Domain.Model;

public class Committee
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid ConferenceId { get; set; }

    public Conference Conference { get; set; } = null!;

    public ICollection<CommitteeMembership> Memberships { get; set; }
        = new List<CommitteeMembership>();
}