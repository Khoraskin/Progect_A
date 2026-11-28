using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;
using Progect_A.Infrastructure.Data;

namespace Progect_A.Infrastructure.Repository;

public class OrganizationRepository : IOrganizationRepository
{
    private readonly Context _context;

    public OrganizationRepository(Context context)
    {
        _context = context;
    }

    public async Task<List<Organization>> GetAllAsync()
    {
        return await _context.Organizations
            .AsNoTracking()
            .OrderBy(o => o.Name)
            .ThenBy(o => o.Id)
            .ToListAsync();
    }

    public async Task<Organization?> GetByIdAsync(Guid id)
    {
        return await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task AddAsync(Organization organization)
    {
        _context.Organizations.Add(organization);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Organization organization)
    {
        _context.Organizations.Update(organization);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Organization organization)
    {
        _context.Organizations.Remove(organization);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasPersonsAsync(Guid id)
    {
        return await _context.Persons
            .AnyAsync(p => p.OrganizationId == id);
    }
}