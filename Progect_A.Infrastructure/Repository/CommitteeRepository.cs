using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;
using Progect_A.Infrastructure.Data;

namespace Progect_A.Infrastructure.Repository;

public class CommitteeRepository : ICommitteeRepository
{
    private readonly Context _context;

    public CommitteeRepository(Context context)
    {
        _context = context;
    }

    public async Task<bool> ConferenceExistsAsync(Guid conferenceId)
    {
        return await _context.Conferences
            .AnyAsync(c => c.Id == conferenceId);
    }

    public async Task<List<Committee>> GetAllAsync(Guid conferenceId)
    {
        return await _context.Committees
            .AsNoTracking()
            .Where(c => c.ConferenceId == conferenceId)
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<Committee?> GetByIdAsync(
        Guid conferenceId,
        Guid id)
    {
        return await _context.Committees
            .FirstOrDefaultAsync(c =>
                c.ConferenceId == conferenceId &&
                c.Id == id);
    }

    public async Task<bool> HasMembersAsync(Guid id)
    {
        return await _context.CommitteeMemberships
            .AnyAsync(m => m.CommitteeId == id);
    }

    public async Task AddAsync(Committee committee)
    {
        _context.Committees.Add(committee);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Committee committee)
    {
        _context.Committees.Update(committee);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Committee committee)
    {
        _context.Committees.Remove(committee);
        await _context.SaveChangesAsync();
    }
}