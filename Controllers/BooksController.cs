using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication9.Data;
using WebApplication9.DTOs;
using WebApplication9.Models;

namespace WebApplication9.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    // GET /books?authorId=1
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks([FromQuery] int? authorId)
    {
        var query = _context.Books
            .Include(b => b.Author)
            .AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        return await query.ToListAsync();
    }

    // GET /books/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return NotFound();

        return book;
    }

    // POST /books
    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(BookCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0)
            return BadRequest();

        var author = await _context.Authors.FindAsync(dto.AuthorId);
        if (author == null)
            return BadRequest();

        var book = new Book
        {
            Title = dto.Title,
            Year = dto.Year,
            AuthorId = dto.AuthorId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    // PUT /books/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, BookCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0)
            return BadRequest();

        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return NotFound();

        var author = await _context.Authors.FindAsync(dto.AuthorId);
        if (author == null)
            return BadRequest();

        book.Title = dto.Title;
        book.Year = dto.Year;
        book.AuthorId = dto.AuthorId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /books/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
