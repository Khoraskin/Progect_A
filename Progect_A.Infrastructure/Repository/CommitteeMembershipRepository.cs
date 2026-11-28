using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;
using Progect_A.Infrastructure.Data;

namespace Progect_A.Infrastructure.Repository;

public class CommitteeMembershipRepository
    : ICommitteeMembershipRepository
{
    private readonly Context _context;

    public CommitteeMembershipRepository(Context context)
    {
        _context = context;
    }

    public async Task<bool> CommitteeExistsAsync(Guid committeeId)
    {
        return await _context.Committees
            .AnyAsync(c => c.Id == committeeId);
    }

    public async Task<bool> PersonExistsAsync(Guid personId)
    {
        return await _context.Persons
            .AnyAsync(p => p.Id == personId);
    }

    public async Task<bool> MembershipExistsAsync(
        Guid committeeId,
        Guid personId)
    {
        return await _context.CommitteeMemberships
            .AnyAsync(m =>
                m.CommitteeId == committeeId &&
                m.PersonId == personId);
    }

    public async Task<List<CommitteeMembership>> GetAllAsync(
        Guid committeeId)
    {
        return await _context.CommitteeMemberships
            .AsNoTracking()
            .Include(m => m.Person)
            .Where(m => m.CommitteeId == committeeId)
            .OrderBy(m => m.Person.LastName)
            .ThenBy(m => m.Person.FirstName)
            .ThenBy(m => m.Id)
            .ToListAsync();
    }

    public async Task<CommitteeMembership?> GetByIdAsync(
        Guid committeeId,
        Guid id)
    {
        return await _context.CommitteeMemberships
            .Include(m => m.Person)
            .FirstOrDefaultAsync(m =>
                m.CommitteeId == committeeId &&
                m.Id == id);
    }

    public async Task AddAsync(CommitteeMembership membership)
    {
        _context.CommitteeMemberships.Add(membership);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CommitteeMembership membership)
    {
        _context.CommitteeMemberships.Update(membership);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(CommitteeMembership membership)
    {
        _context.CommitteeMemberships.Remove(membership);
        await _context.SaveChangesAsync();
    }
}