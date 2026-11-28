using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;
using Progect_A.Infrastructure.Data;

namespace Progect_A.Infrastructure.Repository;

public class VenueRepository : IVenueRepository
{
    private readonly Context _context;

    public VenueRepository(Context context)
    {
        _context = context;
    }

    public async Task<List<Venue>> GetAllAsync()
    {
        return await _context.Venues
            .AsNoTracking()
            .OrderBy(venue => venue.Name)
            .ThenBy(venue => venue.Id)
            .ToListAsync();
    }

    public async Task<Venue?> GetByIdAsync(Guid id)
    {
        return await _context.Venues
            .FirstOrDefaultAsync(venue => venue.Id == id);
    }

    public async Task AddAsync(Venue venue)
    {
        _context.Venues.Add(venue);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Venue venue)
    {
        _context.Venues.Update(venue);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Venue venue)
    {
        _context.Venues.Remove(venue);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsUsedAsync(Guid id)
    {
        return await _context.Conferences
            .AnyAsync(conference =>
                conference.Venues.Any(venue => venue.Id == id));
    }
}