using Microsoft.EntityFrameworkCore;
using Progect_A.Domain.Interfaces;
using Progect_A.Domain.Model;
using Progect_A.Infrastructure.Data;

namespace Progect_A.Infrastructure.Repository;

public class PersonRepository : IPersonRepository
{
    private readonly Context _context;

    public PersonRepository(Context context)
    {
        _context = context;
    }

    public async Task<List<Person>> GetAllAsync()
    {
        return await _context.Persons
            .AsNoTracking()
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ThenBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<Person?> GetByIdAsync(Guid id)
    {
        return await _context.Persons
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Person person)
    {
        _context.Persons.Add(person);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Person person)
    {
        _context.Persons.Update(person);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Person person)
    {
        _context.Persons.Remove(person);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasMembershipsAsync(Guid id)
    {
        return await _context.CommitteeMemberships
            .AnyAsync(m => m.PersonId == id);
    }
}