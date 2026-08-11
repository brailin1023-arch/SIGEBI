using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SIGEBI.Model.Entities;

namespace SIGEBI.Persistence.Interfaces;

public interface IPenaltyRepository
{
    Task<IEnumerable<Penalty>> GetAllAsync();

    Task<Penalty?> GetByIdAsync(Guid id);

    Task<Penalty> CreateAsync(Penalty penalty);

    Task<Penalty?> UpdateAsync(Guid id, Penalty penalty);

    Task<bool> DeleteAsync(Guid id);
}

