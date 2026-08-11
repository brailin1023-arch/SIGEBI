using System;
using Microsoft.EntityFrameworkCore;
using SIGEBI.Application.Interfaces;
using SIGEBI.Persistence.Context;
using BookEntity = SIGEBI.Model.Entities.Book;

namespace SIGEBI.Application.Services;

public class BookService : IBookService
{
    private readonly SchoolContext _context;

    public BookService(SchoolContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BookEntity>> GetAllAsync()
    {
        return await _context.Books.ToListAsync();
    }

    public async Task<BookEntity?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _context.Books.FindAsync(id);
    }

    public async Task<BookEntity> CreateAsync(BookEntity book)
    {
        if (book == null)
            throw new ArgumentNullException(nameof(book));

        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<BookEntity?> UpdateAsync(Guid id, BookEntity book)
    {
        if (id == Guid.Empty)
            return null;

        if (book == null)
            throw new ArgumentNullException(nameof(book));

        var existing = await _context.Books.FindAsync(id);

        if (existing == null)
            return null;

        _context.Entry(existing).CurrentValues.SetValues(book);

        await _context.SaveChangesAsync();

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (id == Guid.Empty)
            return false;

        var existing = await _context.Books.FindAsync(id);

        if (existing == null)
            return false;

        _context.Books.Remove(existing);

        await _context.SaveChangesAsync();

        return true;
    }
}