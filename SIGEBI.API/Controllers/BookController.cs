using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using SIGEBI.Application.Services;
using SIGEBI.Model.Entities;

namespace SIGEBI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET: api/Book
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        return Ok(await _bookService.GetAllAsync());
    }

    // GET: api/Book/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Book>> GetBook(Guid id)
    {
        var book = await _bookService.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        return Ok(book);
    }

    // POST: api/Book
    [HttpPost]
    public async Task<ActionResult<Book>> Create(Book book)
    {
        var created = await _bookService.CreateAsync(book);

        return CreatedAtAction(nameof(GetBook), new { id = created.Id }, created);
    }

    // PUT: api/Book/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, Book book)
    {
        var updated = await _bookService.UpdateAsync(id, book);

        if (updated == null)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/Book/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _bookService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}