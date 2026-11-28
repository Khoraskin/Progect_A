using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;

namespace Progect_A.API.Controllers;

[ApiController]
[Route("api/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly IOrganizationRepository _repository;

    public OrganizationsController(IOrganizationRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var organizations = await _repository.GetAllAsync();

        return Ok(organizations.Select(o => new
        {
            o.Id,
            o.Name,
            o.ShortName,
            o.Country,
            o.City
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var organization = await _repository.GetByIdAsync(id);

        if (organization is null)
        {
            return NotFound(new
            {
                message = "Организация не найдена."
            });
        }

        return Ok(new
        {
            organization.Id,
            organization.Name,
            organization.ShortName,
            organization.Country,
            organization.City
        });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var organization = await _repository.GetByIdAsync(id);

        if (organization is null)
        {
            return NotFound(new
            {
                message = "Организация не найдена."
            });
        }

        if (await _repository.HasPersonsAsync(id))
        {
            return Conflict(new
            {
                message = "Сначала отвяжите людей от организации."
            });
        }

        await _repository.DeleteAsync(organization);

        return NoContent();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateOrganizationRequest request)
    {
        var organization = await _repository.GetByIdAsync(id);

        if (organization is null)
        {
            return NotFound(new
            {
                message = "Организация не найдена."
            });
        }

        organization.Name = request.Name.Trim();
        organization.ShortName = request.ShortName?.Trim();
        organization.Country = request.Country?.Trim();
        organization.City = request.City?.Trim();

        await _repository.UpdateAsync(organization);

        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrganizationRequest request)
    {
        var organization = new Organization
        {
            Name = request.Name.Trim(),
            ShortName = request.ShortName?.Trim(),
            Country = request.Country?.Trim(),
            City = request.City?.Trim()
        };

        await _repository.AddAsync(organization);

        return CreatedAtAction(
            nameof(GetById),
            new { id = organization.Id },
            new
            {
                organization.Id,
                organization.Name,
                organization.ShortName,
                organization.Country,
                organization.City
            });
    }
}

public class UpdateOrganizationRequest
{
    [Required(ErrorMessage = "Укажи название организации.")]
    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Country { get; set; }

    public string? City { get; set; }
}

public class CreateOrganizationRequest
{
    [Required(ErrorMessage = "Укажи название организации.")]
    public string Name { get; set; } = string.Empty;

    public string? ShortName { get; set; }

    public string? Country { get; set; }

    public string? City { get; set; }
}