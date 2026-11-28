using System.ComponentModel.DataAnnotations;

namespace Progect_A.Front.Models;

public sealed class PersonFormModel
{
    [Required(ErrorMessage = "Укажи фамилию.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажи имя.")]
    public string FirstName { get; set; } = string.Empty;

    public string? Patronymic { get; set; }

    public string? AcademicDegree { get; set; }

    public string? AcademicTitle { get; set; }

    public Guid? OrganizationId { get; set; }
}