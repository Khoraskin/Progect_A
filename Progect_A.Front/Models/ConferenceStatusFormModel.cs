using System.ComponentModel.DataAnnotations;

namespace Progect_A.Front.Models;

public sealed class ConferenceStatusFormModel
{
    [Required(ErrorMessage = "Укажи название статуса.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}