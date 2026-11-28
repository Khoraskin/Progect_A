using System.ComponentModel.DataAnnotations;

namespace Progect_A.Front.Models;

public sealed class ConferenceFormModel
{
    [Required(ErrorMessage = "Укажи название конференции.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Level { get; set; }

    public DateTime StartsAt { get; set; } = DateTime.Today.AddDays(7).AddHours(9);

    public DateTime EndsAt { get; set; } = DateTime.Today.AddDays(7).AddHours(12);

    [Required(ErrorMessage = "Укажи формат конференции.")]
    public string Format { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Укажи корректный email.")]
    public string? ContactEmail { get; set; }

    public Guid StatusId { get; set; }
}