using System.ComponentModel.DataAnnotations;

namespace Progect_A.Front.Models;

public sealed class MembershipFormModel
{
    [Required(ErrorMessage = "Выбери человека.")]
    public Guid? PersonId { get; set; }

    [Required(ErrorMessage = "Укажи роль участника.")]
    public string Role { get; set; } = string.Empty;
}