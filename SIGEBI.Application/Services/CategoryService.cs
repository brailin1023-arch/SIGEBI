using System;
using Microsoft.EntityFrameworkCore;
using SIGEBI.Application.Interfaces;
using SIGEBI.Persistence.Context;
using CategoryEntity = SIGEBI.Model.Entities.Category;

namespace SIGEBI.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly SchoolContext _context;

    public CategoryService(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryEntity>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<CategoryEntity?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _context.Categories.FindAsync(id);
    }

    public async Task<CategoryEntity> CreateAsync(CategoryEntity category)
    {
        if (category == null)
            throw new ArgumentNullException(nameof(category));

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<CategoryEntity?> UpdateAsync(Guid id, CategoryEntity category)
    {
        if (id == Guid.Empty)
            return null;

        if (category == null)
            throw new ArgumentNullException(nameof(category));

        var existing = await _context.Categories.FindAsync(id);

        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(category);

        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var existing = await _context.Categories.FindAsync(id);

        if (existing == null)
            return false;

        _context.Categories.Remove(existing);

        await _context.SaveChangesAsync();

        return true;
    }
}