using LoanEntity = SIGEBI.Model.Entities.Loan;

namespace SIGEBI.Application.Interfaces;

public interface ILoanService
{
    Task<IEnumerable<LoanEntity>> GetAllAsync();

    Task<LoanEntity?> GetByIdAsync(Guid id);

    Task<LoanEntity> CreateAsync(LoanEntity loan);

    Task<LoanEntity?> UpdateAsync(Guid id, LoanEntity loan);

    Task<bool> DeleteAsync(Guid id);
}