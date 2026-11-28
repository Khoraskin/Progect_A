using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;

namespace Progect_A.API.Controllers;

[ApiController]
[Route("api/conference-statuses")]
public class ConferenceStatusesController : ControllerBase
{
    private readonly IConferenceStatusRepository _repository;

    public ConferenceStatusesController(
        IConferenceStatusRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var statuses = await _repository.GetAllAsync();

        return Ok(statuses.Select(status => new
        {
            status.Id,
            status.Name,
            status.Description
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var status = await _repository.GetByIdAsync(id);

        if (status is null)
        {
            return NotFound();
        }

        return Ok(new
        {
            status.Id,
            status.Name,
            status.Description
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateConferenceStatusRequest request)
    {
        var status = new ConferenceStatus
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        await _repository.AddAsync(status);

        return CreatedAtAction(
            nameof(GetById),
            new { id = status.Id },
            new
            {
                status.Id,
                status.Name,
                status.Description
            });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateConferenceStatusRequest request)
    {
        var status = await _repository.GetByIdAsync(id);

        if (status is null)
        {
            return NotFound(new
            {
                message = "Статус конференции не найден."
            });
        }

        status.Name = request.Name.Trim();
        status.Description = request.Description?.Trim();

        await _repository.UpdateAsync(status);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var status = await _repository.GetByIdAsync(id);

        if (status is null)
        {
            return NotFound(new
            {
                message = "Статус конференции не найден."
            });
        }

        if (await _repository.IsUsedAsync(id))
        {
            return Conflict(new
            {
                message = "Нельзя удалить статус, который используется конференциями."
            });
        }

        await _repository.DeleteAsync(status);

        return NoContent();
    }
}

public class CreateConferenceStatusRequest
{
    [Required(ErrorMessage = "Укажи название статуса.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}

public class UpdateConferenceStatusRequest
{
    [Required(ErrorMessage = "Укажи название статуса.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}