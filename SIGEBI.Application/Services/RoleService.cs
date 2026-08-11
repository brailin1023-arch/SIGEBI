using System;
using Microsoft.EntityFrameworkCore;
using SIGEBI.Application.Interfaces;
using SIGEBI.Model.Entities;
using SIGEBI.Persistence.Context;

namespace SIGEBI.Application.Services;

public class RoleService : IRoleService
{
    private readonly SchoolContext _context;

    public RoleService(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        return await _context.Roles.ToListAsync();
    }

    public async Task<Role?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _context.Roles.FindAsync(id);
    }

    public async Task<Role> CreateAsync(Role role)
    {
        if (role == null)
            throw new ArgumentNullException(nameof(role));

        _context.Roles.Add(role);
        await _context.SaveChangesAsync();
        return role;
    }

    public async Task<Role?> UpdateAsync(Guid id, Role role)
    {
        if (id == Guid.Empty)
            return null;

        if (role == null)
            throw new ArgumentNullException(nameof(role));

        var current = await _context.Roles.FindAsync(id);

        if (current == null)
            return null;

        current.Name = role.Name;
        current.Description = role.Description;
        current.IsActive = role.IsActive;

        await _context.SaveChangesAsync();

        return current;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var role = await _context.Roles.FindAsync(id);

        if (role == null)
            return false;

        _context.Roles.Remove(role);
        await _context.SaveChangesAsync();

        return true;
    }
}
