using Progect_A.Domain.Model;

namespace Progect_A.Domain.Interfaces;

public interface IVenueRepository
{
    Task<List<Venue>> GetAllAsync();

    Task<Venue?> GetByIdAsync(Guid id);

    Task AddAsync(Venue venue);

    Task UpdateAsync(Venue venue);

    Task DeleteAsync(Venue venue);

    Task<bool> IsUsedAsync(Guid id);
}