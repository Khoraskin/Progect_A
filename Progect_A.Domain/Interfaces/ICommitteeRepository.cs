using Progect_A.Domain.Model;

namespace Progect_A.Domain.Interfaces;

public interface ICommitteeRepository
{
    Task<bool> ConferenceExistsAsync(Guid conferenceId);

    Task<List<Committee>> GetAllAsync(Guid conferenceId);

    Task<Committee?> GetByIdAsync(Guid conferenceId, Guid id);

    Task<bool> HasMembersAsync(Guid id);

    Task AddAsync(Committee committee);

    Task UpdateAsync(Committee committee);

    Task DeleteAsync(Committee committee);
}