using System;
using Microsoft.EntityFrameworkCore;
using SIGEBI.Application.Interfaces;
using SIGEBI.Persistence.Context;
using PenaltyEntity = SIGEBI.Model.Entities.Penalty;

namespace SIGEBI.Application.Services;

public class PenaltyService : IPenaltyService
{
    private readonly SchoolContext _context;

    public PenaltyService(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PenaltyEntity>> GetAllAsync()
    {
        return await _context.Penalties
            .Include(p => p.Loan)
            .ToListAsync();
    }

    public async Task<PenaltyEntity?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _context.Penalties
            .Include(p => p.Loan)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PenaltyEntity> CreateAsync(PenaltyEntity penalty)
    {
        if (penalty == null)
            throw new ArgumentNullException(nameof(penalty));

        _context.Penalties.Add(penalty);
        await _context.SaveChangesAsync();
        return penalty;
    }

    public async Task<PenaltyEntity?> UpdateAsync(Guid id, PenaltyEntity penalty)
    {
        if (id == Guid.Empty)
            return null;

        if (penalty == null)
            throw new ArgumentNullException(nameof(penalty));

        var existing = await _context.Penalties.FindAsync(id);

        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(penalty);

        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var existing = await _context.Penalties.FindAsync(id);

        if (existing == null)
            return false;

        _context.Penalties.Remove(existing);

        await _context.SaveChangesAsync();

        return true;
    }
}