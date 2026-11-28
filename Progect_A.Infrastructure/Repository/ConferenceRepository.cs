using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;
using Progect_A.Infrastructure.Data;

namespace Progect_A.Infrastructure.Repository;

public class ConferenceRepository : IConferenceRepository
{
    private readonly Context _context;

    public ConferenceRepository(Context context)
    {
        _context = context;
    }

    public async Task<List<Conference>> GetAllAsync()
    {
        return await _context.Set<Conference>()
            .AsNoTracking()
            .Include(c => c.Status)
            .OrderBy(c => c.StartsAt)
            .ThenBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<Conference?> GetByIdAsync(Guid id)
    {
        return await _context.Set<Conference>()
            .Include(c => c.Status)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Conference?> GetWithVenuesAsync(Guid id)
    {
        return await _context.Conferences
            .Include(c => c.Venues)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> StatusExistsAsync(Guid statusId)
    {
        return await _context.Set<ConferenceStatus>()
            .AnyAsync(s => s.Id == statusId);
    }

    public async Task<Venue?> GetVenueByIdAsync(Guid venueId)
    {
        return await _context.Venues
            .FirstOrDefaultAsync(v => v.Id == venueId);
    }

    public async Task AddAsync(Conference conference)
    {
        _context.Set<Conference>().Add(conference);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Conference conference)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Conference conference)
    {
        _context.Set<Conference>().Remove(conference);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}