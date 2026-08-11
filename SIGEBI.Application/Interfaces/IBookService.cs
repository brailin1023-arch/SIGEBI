using BookEntity = SIGEBI.Model.Entities.Book;

namespace SIGEBI.Application.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookEntity>> GetAllAsync();

    Task<BookEntity?> GetByIdAsync(Guid id);

    Task<BookEntity> CreateAsync(BookEntity book);

    Task<BookEntity?> UpdateAsync(Guid id, BookEntity book);

    Task<bool> DeleteAsync(Guid id);
}