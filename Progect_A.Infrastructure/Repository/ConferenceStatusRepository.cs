using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;
using Progect_A.Infrastructure.Data;

namespace Progect_A.Infrastructure.Repository;

public class ConferenceStatusRepository : IConferenceStatusRepository
{
    private readonly Context _context;

    public ConferenceStatusRepository(Context context)
    {
        _context = context;
    }

    public async Task<List<ConferenceStatus>> GetAllAsync()
    {
        return await _context.ConferenceStatuses
            .AsNoTracking()
            .OrderBy(status => status.Name)
            .ThenBy(status => status.Id)
            .ToListAsync();
    }

    public async Task<ConferenceStatus?> GetByIdAsync(Guid id)
    {
        return await _context.ConferenceStatuses
            .FirstOrDefaultAsync(status => status.Id == id);
    }

    public async Task AddAsync(ConferenceStatus status)
    {
        _context.ConferenceStatuses.Add(status);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ConferenceStatus status)
    {
        _context.ConferenceStatuses.Update(status);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(ConferenceStatus status)
    {
        _context.ConferenceStatuses.Remove(status);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsUsedAsync(Guid id)
    {
        return await _context.Conferences
            .AnyAsync(conference => conference.StatusId == id);
    }
}