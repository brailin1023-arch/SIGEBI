using System;
using Microsoft.EntityFrameworkCore;
using SIGEBI.Application.Interfaces;
using SIGEBI.Model.Entities;
using SIGEBI.Persistence.Context;

namespace SIGEBI.Application.Services;

public class LoanService : ILoanService
{
    private readonly SchoolContext _context;

    public LoanService(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Loan>> GetAllAsync()
    {
        return await _context.Loans
            .Include(l => l.User)
            .Include(l => l.Book)
            .Include(l => l.Penalty)
            .ToListAsync();
    }

    public async Task<Loan?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _context.Loans
            .Include(l => l.User)
            .Include(l => l.Book)
            .Include(l => l.Penalty)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<Loan> CreateAsync(Loan loan)
    {
        if (loan == null)
            throw new ArgumentNullException(nameof(loan));

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();
        return loan;
    }

    public async Task<Loan?> UpdateAsync(Guid id, Loan loan)
    {
        if (id == Guid.Empty)
            return null;

        if (loan == null)
            throw new ArgumentNullException(nameof(loan));

        var current = await _context.Loans.FindAsync(id);

        if (current == null)
            return null;

        current.LoanDate = loan.LoanDate;
        current.DueDate = loan.DueDate;
        current.ReturnDate = loan.ReturnDate;
        current.Status = loan.Status;
        current.UserId = loan.UserId;
        current.BookId = loan.BookId;

        await _context.SaveChangesAsync();

        return current;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var loan = await _context.Loans.FindAsync(id);

        if (loan == null)
            return false;

        _context.Loans.Remove(loan);
        await _context.SaveChangesAsync();

        return true;
    }
}