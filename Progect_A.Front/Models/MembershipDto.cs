namespace Progect_A.Front.Models;

public sealed class MembershipDto
{
    public Guid Id { get; set; }

    public Guid CommitteeId { get; set; }

    public Guid PersonId { get; set; }

    public string Role { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? Patronymic { get; set; }

    public string? AcademicDegree { get; set; }

    public string? AcademicTitle { get; set; }
}