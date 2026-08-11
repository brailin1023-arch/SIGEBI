using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SIGEBI.Model.Entities;

namespace SIGEBI.Persistence.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();

    Task<Book?> GetByIdAsync(Guid id);

    Task<Book> CreateAsync(Book book);

    Task<Book?> UpdateAsync(Guid id, Book book);

    Task<bool> DeleteAsync(Guid id);
}

