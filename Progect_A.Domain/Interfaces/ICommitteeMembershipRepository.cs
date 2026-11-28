using Progect_A.Domain.Model;

namespace Progect_A.Domain.Interfaces;

public interface ICommitteeMembershipRepository
{
    Task<bool> CommitteeExistsAsync(Guid committeeId);

    Task<bool> PersonExistsAsync(Guid personId);

    Task<bool> MembershipExistsAsync(Guid committeeId, Guid personId);

    Task<List<CommitteeMembership>> GetAllAsync(Guid committeeId);

    Task<CommitteeMembership?> GetByIdAsync(Guid committeeId, Guid id);

    Task AddAsync(CommitteeMembership membership);

    Task UpdateAsync(CommitteeMembership membership);

    Task DeleteAsync(CommitteeMembership membership);
}