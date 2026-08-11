using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SIGEBI.Model.Entities;

namespace SIGEBI.Persistence.Interfaces;

public interface IRolRepository
{
    Task<IEnumerable<Role>> GetAllAsync();

    Task<Role?> GetByIdAsync(Guid id);

    Task<Role> CreateAsync(Role role);

    Task<Role?> UpdateAsync(Guid id, Role role);

    Task<bool> DeleteAsync(Guid id);
}

