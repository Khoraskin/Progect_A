using System.ComponentModel.DataAnnotations;

namespace Progect_A.Front.Models;

public sealed class CommitteeFormModel
{
    [Required(ErrorMessage = "Укажи тип комитета.")]
    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }
}