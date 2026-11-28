using Progect_A.Domain.Model;

namespace Progect_A.Domain.Interfaces;

public interface IConferenceStatusRepository
{
    Task<List<ConferenceStatus>> GetAllAsync();

    Task<ConferenceStatus?> GetByIdAsync(Guid id);

    Task AddAsync(ConferenceStatus status);

    Task UpdateAsync(ConferenceStatus status);

    Task DeleteAsync(ConferenceStatus status);

    Task<bool> IsUsedAsync(Guid id);
}