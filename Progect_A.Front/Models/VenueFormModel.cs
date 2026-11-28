using System.ComponentModel.DataAnnotations;

namespace Progect_A.Front.Models;

public sealed class VenueFormModel
{
    [Required(ErrorMessage = "Укажи название площадки.")]
    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? Address { get; set; }

    public string? Room { get; set; }

    public string? OnlineUrl { get; set; }
}