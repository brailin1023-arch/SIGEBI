using System;
using Microsoft.EntityFrameworkCore;
using SIGEBI.Application.Interfaces;
using SIGEBI.Model.Entities;
using SIGEBI.Persistence.Context;

namespace SIGEBI.Application.Services;

public class UserService : IUserService
{
    private readonly SchoolContext _context;

    public UserService(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.Role)
            .ToListAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> CreateAsync(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return user;
    }

    public async Task<User?> UpdateAsync(Guid id, User user)
    {
        if (id == Guid.Empty)
            return null;

        if (user == null)
            throw new ArgumentNullException(nameof(user));

        var current = await _context.Users.FindAsync(id);

        if (current == null)
            return null;

        current.FirstName = user.FirstName;
        current.LastName = user.LastName;
        current.UserName = user.UserName;
        current.Email = user.Email;
        current.PasswordHash = user.PasswordHash;
        current.Status = user.Status;
        current.RoleId = user.RoleId;

        await _context.SaveChangesAsync();

        return current;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return false;

        _context.Users.Remove(user);

        await _context.SaveChangesAsync();

        return true;
    }
}
