namespace Progect_A.Domain.Model;

public class Person
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? Patronymic { get; set; }

    public string? AcademicDegree { get; set; }

    public string? AcademicTitle { get; set; }

    public Guid? OrganizationId { get; set; }

    public Organization? Organization { get; set; }

    public ICollection<CommitteeMembership> Memberships { get; set; }
        = new List<CommitteeMembership>();
}