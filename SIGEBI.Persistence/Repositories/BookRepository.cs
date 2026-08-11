using Microsoft.EntityFrameworkCore;
using SIGEBI.Persistence.Context;
using SIGEBI.Model.Entities;
using SIGEBI.Persistence.Interfaces;

namespace SIGEBI.Persistence.Repositories;

public class BookRepository : IBookRepository
{
    private readonly SchoolContext _context;

    public BookRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books.ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(Guid id)
    {
        return await _context.Books.FindAsync(id);
    }

    public async Task<Book> CreateAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book?> UpdateAsync(Guid id, Book book)
    {
        var existing = await _context.Books.FindAsync(id);
        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(book);
        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _context.Books.FindAsync(id);
        if (existing == null)
            return false;

        _context.Books.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}

