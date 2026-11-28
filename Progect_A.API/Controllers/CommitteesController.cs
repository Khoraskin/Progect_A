using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;

namespace Progect_A.API.Controllers;

[ApiController]
[Route("api/conferences/{conferenceId:guid}/committees")]
public class CommitteesController : ControllerBase
{
    private readonly ICommitteeRepository _repository;

    public CommitteesController(ICommitteeRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid conferenceId)
    {
        var conferenceExists = await _repository
            .ConferenceExistsAsync(conferenceId);

        if (!conferenceExists)
        {
            return NotFound(new
            {
                message = "Конференция не найдена."
            });
        }

        var committees = await _repository.GetAllAsync(conferenceId);

        return Ok(committees.Select(c => new
        {
            c.Id,
            c.Type,
            c.Description,
            c.ConferenceId
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid conferenceId,
        Guid id)
    {
        var committee = await _repository
            .GetByIdAsync(conferenceId, id);

        if (committee is null)
        {
            return NotFound(new
            {
                message = "Комитет этой конференции не найден."
            });
        }

        return Ok(new
        {
            committee.Id,
            committee.Type,
            committee.Description,
            committee.ConferenceId
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid conferenceId,
        [FromBody] CreateCommitteeRequest request)
    {
        var conferenceExists = await _repository
            .ConferenceExistsAsync(conferenceId);

        if (!conferenceExists)
        {
            return NotFound(new
            {
                message = "Конференция не найдена."
            });
        }

        var committee = new Committee
        {
            Type = request.Type.Trim(),
            Description = request.Description?.Trim(),
            ConferenceId = conferenceId
        };

        await _repository.AddAsync(committee);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                conferenceId,
                id = committee.Id
            },
            new
            {
                committee.Id,
                committee.Type,
                committee.Description,
                committee.ConferenceId
            });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid conferenceId,
        Guid id,
        [FromBody] UpdateCommitteeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Type))
        {
            return BadRequest(new
            {
                message = "Укажи тип комитета."
            });
        }

        var committee = await _repository
            .GetByIdAsync(conferenceId, id);

        if (committee is null)
        {
            return NotFound(new
            {
                message = "Комитет не найден."
            });
        }

        committee.Type = request.Type.Trim();
        committee.Description = request.Description?.Trim();

        await _repository.UpdateAsync(committee);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid conferenceId,
        Guid id)
    {
        var committee = await _repository
            .GetByIdAsync(conferenceId, id);

        if (committee is null)
        {
            return NotFound(new
            {
                message = "Комитет не найден."
            });
        }

        if (await _repository.HasMembersAsync(id))
        {
            return Conflict(new
            {
                message = "Сначала удалите участников из состава комитета."
            });
        }

        await _repository.DeleteAsync(committee);

        return NoContent();
    }
}

public class UpdateCommitteeRequest
{
    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }
}

public class CreateCommitteeRequest
{
    [Required(ErrorMessage = "Укажи тип комитета.")]
    public string Type { get; set; } = string.Empty;

    public string? Description { get; set; }
}