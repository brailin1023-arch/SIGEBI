using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SIGEBI.Model.Entities;

namespace SIGEBI.Persistence.Interfaces;

public interface ILoanRepository
{
    Task<IEnumerable<Loan>> GetAllAsync();

    Task<Loan?> GetByIdAsync(Guid id);

    Task<Loan> CreateAsync(Loan loan);

    Task<Loan?> UpdateAsync(Guid id, Loan loan);

    Task<bool> DeleteAsync(Guid id);
}

