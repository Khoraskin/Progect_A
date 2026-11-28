using Progect_A.Domain.Model;

namespace Progect_A.Domain.Interfaces;

public interface IConferenceRepository
{
    Task<List<Conference>> GetAllAsync();

    Task<Conference?> GetByIdAsync(Guid id);

    Task<Conference?> GetWithVenuesAsync(Guid id);

    Task<bool> StatusExistsAsync(Guid statusId);

    Task<Venue?> GetVenueByIdAsync(Guid venueId);

    Task AddAsync(Conference conference);

    Task UpdateAsync(Conference conference);

    Task DeleteAsync(Conference conference);

    Task SaveChangesAsync();
}