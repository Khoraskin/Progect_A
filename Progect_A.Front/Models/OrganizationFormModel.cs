using System.ComponentModel.DataAnnotations;

namespace Progect_A.Front.Models;

public sealed class OrganizationFormModel
{
    [Required(ErrorMessage = "Укажи название организации.")]
    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Country { get; set; }

    public string? City { get; set; }
}