namespace Progect_A.Front.Models;

public sealed class PersonDto
{
    public Guid Id { get; set; }

    public string LastName { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string? Patronymic { get; set; }

    public string? AcademicDegree { get; set; }

    public string? AcademicTitle { get; set; }

    public Guid? OrganizationId { get; set; }
}