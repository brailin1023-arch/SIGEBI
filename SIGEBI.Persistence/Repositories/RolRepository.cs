using Microsoft.EntityFrameworkCore;
using SIGEBI.Persistence.Context;
using SIGEBI.Model.Entities;
using SIGEBI.Persistence.Interfaces;

namespace SIGEBI.Persistence.Repositories;

public class RolRepository : IRolRepository
{
    private readonly SchoolContext _context;

    public RolRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        return await _context.Roles.ToListAsync();
    }

    public async Task<Role?> GetByIdAsync(Guid id)
    {
        return await _context.Roles.FindAsync(id);
    }

    public async Task<Role> CreateAsync(Role role)
    {
        _context.Roles.Add(role);
        await _context.SaveChangesAsync();
        return role;
    }

    public async Task<Role?> UpdateAsync(Guid id, Role role)
    {
        var existing = await _context.Roles.FindAsync(id);
        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(role);
        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _context.Roles.FindAsync(id);
        if (existing == null)
            return false;

        _context.Roles.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}

