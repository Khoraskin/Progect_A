using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;

namespace Progect_A.API.Controllers;

[ApiController]
[Route("api/venues")]
public class VenuesController : ControllerBase
{
    private readonly IVenueRepository _repository;

    public VenuesController(IVenueRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var venues = await _repository.GetAllAsync();

        return Ok(venues.Select(v => new
        {
            v.Id,
            v.Name,
            v.City,
            v.Address,
            v.Room,
            v.OnlineUrl
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var venue = await _repository.GetByIdAsync(id);

        if (venue is null)
        {
            return NotFound(new
            {
                message = "Площадка не найдена."
            });
        }

        return Ok(new
        {
            venue.Id,
            venue.Name,
            venue.City,
            venue.Address,
            venue.Room,
            venue.OnlineUrl
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateVenueRequest request)
    {
        var venue = new Venue
        {
            Name = request.Name.Trim(),
            City = request.City?.Trim(),
            Address = request.Address?.Trim(),
            Room = request.Room?.Trim(),
            OnlineUrl = request.OnlineUrl?.Trim()
        };

        await _repository.AddAsync(venue);

        return CreatedAtAction(
            nameof(GetById),
            new { id = venue.Id },
            new
            {
                venue.Id,
                venue.Name,
                venue.City,
                venue.Address,
                venue.Room,
                venue.OnlineUrl
            });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateVenueRequest request)
    {
        var venue = await _repository.GetByIdAsync(id);

        if (venue is null)
        {
            return NotFound(new
            {
                message = "Площадка не найдена."
            });
        }

        venue.Name = request.Name.Trim();
        venue.City = request.City?.Trim();
        venue.Address = request.Address?.Trim();
        venue.Room = request.Room?.Trim();
        venue.OnlineUrl = request.OnlineUrl?.Trim();

        await _repository.UpdateAsync(venue);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var venue = await _repository.GetByIdAsync(id);

        if (venue is null)
        {
            return NotFound(new
            {
                message = "Площадка не найдена."
            });
        }

        if (await _repository.IsUsedAsync(id))
        {
            return Conflict(new
            {
                message = "Нельзя удалить площадку, связанную с конференциями."
            });
        }

        await _repository.DeleteAsync(venue);

        return NoContent();
    }
}

public class CreateVenueRequest
{
    [Required(ErrorMessage = "Укажи название площадки.")]
    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? Address { get; set; }

    public string? Room { get; set; }

    [Url(ErrorMessage = "Укажи корректную ссылку.")]
    public string? OnlineUrl { get; set; }
}

public class UpdateVenueRequest
{
    [Required(ErrorMessage = "Укажи название площадки.")]
    public string Name { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? Address { get; set; }

    public string? Room { get; set; }

    [Url(ErrorMessage = "Укажи корректную ссылку.")]
    public string? OnlineUrl { get; set; }
}