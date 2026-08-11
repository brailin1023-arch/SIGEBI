using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SIGEBI.Model.Entities;

namespace SIGEBI.Persistence.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(Guid id);

    Task<Category> CreateAsync(Category category);

    Task<Category?> UpdateAsync(Guid id, Category category);

    Task<bool> DeleteAsync(Guid id);
}

