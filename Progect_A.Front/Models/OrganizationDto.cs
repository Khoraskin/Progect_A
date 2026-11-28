namespace Progect_A.Front.Models;

public sealed class OrganizationDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Country { get; set; }

    public string? City { get; set; }
}