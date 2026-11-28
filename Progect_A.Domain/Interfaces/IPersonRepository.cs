using Progect_A.Domain.Model;

namespace Progect_A.Domain.Interfaces;

public interface IPersonRepository
{
    Task<List<Person>> GetAllAsync();

    Task<Person?> GetByIdAsync(Guid id);

    Task AddAsync(Person person);

    Task UpdateAsync(Person person);

    Task DeleteAsync(Person person);

    Task<bool> HasMembershipsAsync(Guid id);
}