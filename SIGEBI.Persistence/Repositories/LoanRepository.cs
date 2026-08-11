using Microsoft.EntityFrameworkCore;
using SIGEBI.Persistence.Context;
using SIGEBI.Model.Entities;
using SIGEBI.Persistence.Interfaces;

namespace SIGEBI.Persistence.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly SchoolContext _context;

    public LoanRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Loan>> GetAllAsync()
    {
        return await _context.Loans.ToListAsync();
    }

    public async Task<Loan?> GetByIdAsync(Guid id)
    {
        return await _context.Loans.FindAsync(id);
    }

    public async Task<Loan> CreateAsync(Loan loan)
    {
        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan?> UpdateAsync(Guid id, Loan loan)
    {
        var existing = await _context.Loans.FindAsync(id);
        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(loan);
        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _context.Loans.FindAsync(id);
        if (existing == null)
            return false;

        _context.Loans.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}

