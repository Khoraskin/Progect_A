using Progect_A.Domain.Model;

namespace Progect_A.Domain.Interfaces;

public interface IOrganizationRepository
{
    Task<List<Organization>> GetAllAsync();

    Task<Organization?> GetByIdAsync(Guid id);

    Task AddAsync(Organization organization);

    Task UpdateAsync(Organization organization);

    Task DeleteAsync(Organization organization);

    Task<bool> HasPersonsAsync(Guid id);
}