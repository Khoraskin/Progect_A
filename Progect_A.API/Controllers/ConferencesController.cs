using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;

namespace Progect_A.API.Controllers;

[ApiController]
[Route("api/conferences")]
public class ConferencesController : ControllerBase
{
    private readonly IConferenceRepository _repository;

    public ConferencesController(IConferenceRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var conferences = await _repository.GetAllAsync();

        return Ok(conferences.Select(c => new
        {
            c.Id,
            c.Name,
            c.Description,
            c.Level,
            c.StartsAt,
            c.EndsAt,
            c.Format,
            c.ContactEmail,
            c.StatusId,
            StatusName = c.Status.Name
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var conference = await _repository.GetByIdAsync(id);

        if (conference is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            conference.Id,
            conference.Name,
            conference.Description,
            conference.Level,
            conference.StartsAt,
            conference.EndsAt,
            conference.Format,
            conference.ContactEmail,
            conference.StatusId,
            StatusName = conference.Status.Name
        });
    }

    [HttpGet("{id:guid}/venues")]
    public async Task<IActionResult> GetVenues(Guid id)
    {
        var conference = await _repository.GetWithVenuesAsync(id);

        if (conference is null)
        {
            return NotFound(new
            {
                message = "Конференция не найдена."
            });
        }

        var venues = conference.Venues
            .OrderBy(v => v.Name)
            .Select(v => new
            {
                v.Id,
                v.Name,
                v.City,
                v.Address,
                v.Room,
                v.OnlineUrl
            });

        return Ok(venues);
    }

    [HttpPut("{id:guid}/venues/{venueId:guid}")]
    public async Task<IActionResult> AddVenue(Guid id, Guid venueId)
    {
        var conference = await _repository.GetWithVenuesAsync(id);

        if (conference is null)
        {
            return NotFound(new
            {
                message = "Конференция не найдена."
            });
        }

        var venue = await _repository.GetVenueByIdAsync(venueId);

        if (venue is null)
        {
            return NotFound(new
            {
                message = "Площадка не найдена."
            });
        }

        if (conference.Venues.Any(v => v.Id == venueId))
        {
            return NoContent();
        }

        conference.Venues.Add(venue);
        await _repository.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}/venues/{venueId:guid}")]
    public async Task<IActionResult> RemoveVenue(Guid id, Guid venueId)
    {
        var conference = await _repository.GetWithVenuesAsync(id);

        if (conference is null)
        {
            return NotFound(new
            {
                message = "Конференция не найдена."
            });
        }

        var venue = conference.Venues
            .FirstOrDefault(v => v.Id == venueId);

        if (venue is null)
        {
            return NotFound(new
            {
                message = "Площадка не привязана к этой конференции."
            });
        }

        conference.Venues.Remove(venue);
        await _repository.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var conference = await _repository.GetByIdAsync(id);

        if (conference is null)
        {
            return NotFound(new
            {
                message = "Конференция не найдена."
            });
        }

        await _repository.DeleteAsync(conference);

        return NoContent();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] CreateConferenceRequest request)
    {
        var conference = await _repository.GetByIdAsync(id);

        if (conference is null)
        {
            return NotFound(new
            {
                message = "Конференция не найдена."
            });
        }

        if (request.StartsAt == default || request.EndsAt == default)
        {
            return BadRequest(new
            {
                message = "Укажи даты начала и окончания конференции."
            });
        }

        if (request.StartsAt.Kind != DateTimeKind.Utc ||
            request.EndsAt.Kind != DateTimeKind.Utc)
        {
            return BadRequest(new
            {
                message = "Передавай даты в UTC с буквой Z в конце."
            });
        }

        if (request.EndsAt <= request.StartsAt)
        {
            return BadRequest(new
            {
                message = "Окончание конференции должно быть позже начала."
            });
        }

        var statusExists = await _repository
            .StatusExistsAsync(request.StatusId);

        if (!statusExists)
        {
            return BadRequest(new
            {
                message = "Статус с указанным StatusId не найден."
            });
        }

        conference.Name = request.Name.Trim();
        conference.Description = request.Description?.Trim();
        conference.Level = request.Level?.Trim();
        conference.StartsAt = request.StartsAt;
        conference.EndsAt = request.EndsAt;
        conference.Format = request.Format.Trim();
        conference.ContactEmail = request.ContactEmail?.Trim();
        conference.StatusId = request.StatusId;

        await _repository.UpdateAsync(conference);

        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateConferenceRequest request)
    {
        if (request.StartsAt == default || request.EndsAt == default)
        {
            return BadRequest(new
            {
                message = "Укажи даты начала и окончания конференции."
            });
        }

        if (request.StartsAt.Kind != DateTimeKind.Utc ||
            request.EndsAt.Kind != DateTimeKind.Utc)
        {
            return BadRequest(new
            {
                message = "Передавай даты в UTC с буквой Z в конце."
            });
        }

        if (request.EndsAt <= request.StartsAt)
        {
            return BadRequest(new
            {
                message = "Окончание конференции должно быть позже начала."
            });
        }

        var statusExists = await _repository
            .StatusExistsAsync(request.StatusId);

        if (!statusExists)
        {
            return BadRequest(new
            {
                message = "Статус с указанным StatusId не найден."
            });
        }

        var conference = new Conference
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Level = request.Level?.Trim(),
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            Format = request.Format.Trim(),
            ContactEmail = request.ContactEmail?.Trim(),
            StatusId = request.StatusId
        };

        await _repository.AddAsync(conference);

        return CreatedAtAction(
            nameof(GetById),
            new { id = conference.Id },
            new
            {
                conference.Id,
                conference.Name,
                conference.Description,
                conference.Level,
                conference.StartsAt,
                conference.EndsAt,
                conference.Format,
                conference.ContactEmail,
                conference.StatusId
            });
    }
}

public class CreateConferenceRequest
{
    [Required(ErrorMessage = "Укажи название конференции.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Level { get; set; }

    public DateTime StartsAt { get; set; }

    public DateTime EndsAt { get; set; }

    [Required(ErrorMessage = "Укажи формат конференции.")]
    public string Format { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Укажи корректный email.")]
    public string? ContactEmail { get; set; }

    public Guid StatusId { get; set; }
}