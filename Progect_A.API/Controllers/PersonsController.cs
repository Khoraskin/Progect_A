using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;

namespace Progect_A.API.Controllers;

[ApiController]
[Route("api/persons")]
public class PersonsController : ControllerBase
{
    private readonly IPersonRepository _repository;
    private readonly IOrganizationRepository _organizationRepository;

    public PersonsController(
        IPersonRepository repository,
        IOrganizationRepository organizationRepository)
    {
        _repository = repository;
        _organizationRepository = organizationRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var persons = await _repository.GetAllAsync();

        return Ok(persons.Select(p => new
        {
            p.Id,
            p.LastName,
            p.FirstName,
            p.Patronymic,
            p.AcademicDegree,
            p.AcademicTitle,
            p.OrganizationId
        }));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person is null)
        {
            return NotFound(new
            {
                message = "Человек не найден."
            });
        }

        return Ok(new
        {
            person.Id,
            person.LastName,
            person.FirstName,
            person.Patronymic,
            person.AcademicDegree,
            person.AcademicTitle,
            person.OrganizationId
        });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdatePersonRequest request)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person is null)
        {
            return NotFound(new
            {
                message = "Человек не найден."
            });
        }

        if (request.OrganizationId.HasValue)
        {
            var organization = await _organizationRepository
                .GetByIdAsync(request.OrganizationId.Value);

            if (organization is null)
            {
                return BadRequest(new
                {
                    message = "Организация с указанным OrganizationId не найдена."
                });
            }
        }

        person.LastName = request.LastName.Trim();
        person.FirstName = request.FirstName.Trim();
        person.Patronymic = request.Patronymic?.Trim();
        person.AcademicDegree = request.AcademicDegree?.Trim();
        person.AcademicTitle = request.AcademicTitle?.Trim();
        person.OrganizationId = request.OrganizationId;

        await _repository.UpdateAsync(person);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var person = await _repository.GetByIdAsync(id);

        if (person is null)
        {
            return NotFound(new
            {
                message = "Человек не найден."
            });
        }

        if (await _repository.HasMembershipsAsync(id))
        {
            return Conflict(new
            {
                message = "Сначала удалите человека из состава комитетов."
            });
        }

        await _repository.DeleteAsync(person);

        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePersonRequest request)
    {
        if (request.OrganizationId.HasValue)
        {
            var organization = await _organizationRepository
                .GetByIdAsync(request.OrganizationId.Value);

            if (organization is null)
            {
                return BadRequest(new
                {
                    message = "Организация с указанным OrganizationId не найдена."
                });
            }
        }

        var person = new Person
        {
            LastName = request.LastName.Trim(),
            FirstName = request.FirstName.Trim(),
            Patronymic = request.Patronymic?.Trim(),
            AcademicDegree = request.AcademicDegree?.Trim(),
            AcademicTitle = request.AcademicTitle?.Trim(),
            OrganizationId = request.OrganizationId
        };

        await _repository.AddAsync(person);

        return CreatedAtAction(
            nameof(GetById),
            new { id = person.Id },
            new
            {
                person.Id,
                person.LastName,
                person.FirstName,
                person.Patronymic,
                person.AcademicDegree,
                person.AcademicTitle,
                person.OrganizationId
            });
    }
}

public class UpdatePersonRequest
{
    [Required(ErrorMessage = "Укажи фамилию.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажи имя.")]
    public string FirstName { get; set; } = string.Empty;

    public string? Patronymic { get; set; }

    public string? AcademicDegree { get; set; }

    public string? AcademicTitle { get; set; }

    public Guid? OrganizationId { get; set; }
}

public class CreatePersonRequest
{
    [Required(ErrorMessage = "Укажи фамилию.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажи имя.")]
    public string FirstName { get; set; } = string.Empty;

    public string? Patronymic { get; set; }

    public string? AcademicDegree { get; set; }

    public string? AcademicTitle { get; set; }

    public Guid? OrganizationId { get; set; }
}