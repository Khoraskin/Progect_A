using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;

namespace Progect_A.API.Controllers;

[ApiController]
[Route("api/committees/{committeeId:guid}/memberships")]
public class CommitteeMembershipsController : ControllerBase
{
    private readonly ICommitteeMembershipRepository _repository;

    public CommitteeMembershipsController(
        ICommitteeMembershipRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(Guid committeeId)
    {
        var committeeExists = await _repository
            .CommitteeExistsAsync(committeeId);

        if (!committeeExists)
        {
            return NotFound(new
            {
                message = "Комитет не найден."
            });
        }

        var memberships = await _repository.GetAllAsync(committeeId);

        return Ok(memberships.Select(m => new
        {
            m.Id,
            m.CommitteeId,
            m.PersonId,
            m.Role,
            m.Person.LastName,
            m.Person.FirstName,
            m.Person.Patronymic,
            m.Person.AcademicDegree,
            m.Person.AcademicTitle
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid committeeId,
        Guid id)
    {
        var membership = await _repository
            .GetByIdAsync(committeeId, id);

        if (membership is null)
        {
            return NotFound(new
            {
                message = "Участие в комитете не найдено."
            });
        }

        return Ok(new
        {
            membership.Id,
            membership.CommitteeId,
            membership.PersonId,
            membership.Role,
            membership.Person.LastName,
            membership.Person.FirstName,
            membership.Person.Patronymic,
            membership.Person.AcademicDegree,
            membership.Person.AcademicTitle
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid committeeId,
        [FromBody] CreateCommitteeMembershipRequest request)
    {
        var committeeExists = await _repository
            .CommitteeExistsAsync(committeeId);

        if (!committeeExists)
        {
            return NotFound(new
            {
                message = "Комитет не найден."
            });
        }

        var personExists = await _repository
            .PersonExistsAsync(request.PersonId);

        if (!personExists)
        {
            return BadRequest(new
            {
                message = "Человек с указанным PersonId не найден."
            });
        }

        var membershipExists = await _repository
            .MembershipExistsAsync(committeeId, request.PersonId);

        if (membershipExists)
        {
            return Conflict(new
            {
                message = "Этот человек уже включён в комитет."
            });
        }

        var membership = new CommitteeMembership
        {
            CommitteeId = committeeId,
            PersonId = request.PersonId,
            Role = request.Role.Trim()
        };

        await _repository.AddAsync(membership);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                committeeId,
                id = membership.Id
            },
            new
            {
                membership.Id,
                membership.CommitteeId,
                membership.PersonId,
                membership.Role
            });
    }

    [HttpPut("{id:guid}/role")]
    public async Task<IActionResult> UpdateRole(
        Guid committeeId,
        Guid id,
        [FromBody] UpdateCommitteeMembershipRoleRequest request)
    {
        var membership = await _repository
            .GetByIdAsync(committeeId, id);

        if (membership is null)
        {
            return NotFound(new
            {
                message = "Участие в комитете не найдено."
            });
        }

        membership.Role = request.Role.Trim();

        await _repository.UpdateAsync(membership);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid committeeId,
        Guid id)
    {
        var membership = await _repository
            .GetByIdAsync(committeeId, id);

        if (membership is null)
        {
            return NotFound(new
            {
                message = "Участие в комитете не найдено."
            });
        }

        await _repository.DeleteAsync(membership);

        return NoContent();
    }
}

public class CreateCommitteeMembershipRequest
{
    public Guid PersonId { get; set; }

    [Required(ErrorMessage = "Укажи роль участника.")]
    public string Role { get; set; } = string.Empty;
}

public class UpdateCommitteeMembershipRoleRequest
{
    [Required(ErrorMessage = "Укажи роль участника.")]
    public string Role { get; set; } = string.Empty;
}