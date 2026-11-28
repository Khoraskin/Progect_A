namespace Progect_A.Domain.Model;

public class Organization
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Country { get; set; }

    public string? City { get; set; }

    public ICollection<Person> Persons { get; set; }
        = new List<Person>();
}