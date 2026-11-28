namespace Progect_A.Domain.Model;

public class CommitteeMembership
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Role { get; set; } = string.Empty;

    public Guid CommitteeId { get; set; }

    public Guid PersonId { get; set; }

    public Committee Committee { get; set; } = null!;

    public Person Person { get; set; } = null!;
}