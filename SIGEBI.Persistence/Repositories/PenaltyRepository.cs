using Microsoft.EntityFrameworkCore;
using SIGEBI.Persistence.Context;
using SIGEBI.Model.Entities;
using SIGEBI.Persistence.Interfaces;

namespace SIGEBI.Persistence.Repositories;

public class PenaltyRepository : IPenaltyRepository
{
    private readonly SchoolContext _context;

    public PenaltyRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Penalty>> GetAllAsync()
    {
        return await _context.Penalties.ToListAsync();
    }

    public async Task<Penalty?> GetByIdAsync(Guid id)
    {
        return await _context.Penalties.FindAsync(id);
    }

    public async Task<Penalty> CreateAsync(Penalty penalty)
    {
        _context.Penalties.Add(penalty);
        await _context.SaveChangesAsync();
        return penalty;
    }

    public async Task<Penalty?> UpdateAsync(Guid id, Penalty penalty)
    {
        var existing = await _context.Penalties.FindAsync(id);
        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(penalty);
        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _context.Penalties.FindAsync(id);
        if (existing == null)
            return false;

        _context.Penalties.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}

