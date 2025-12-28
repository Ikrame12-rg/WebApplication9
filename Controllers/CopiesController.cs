using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication9.Data;
using WebApplication9.Models;

namespace WebApplication9.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly LibraryContext _context;

    public CopiesController(LibraryContext context)
    {
        _context = context;
    }

    // GET /copies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Copy>>> GetCopies()
    {
        return await _context.Copies
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .ToListAsync();
    }

    // GET /copies/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Copy>> GetCopy(int id)
    {
        var copy = await _context.Copies
            .Include(c => c.Book)
            .ThenInclude(b => b.Author)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (copy == null)
            return NotFound();

        return copy;
    }

    // POST /copies
    [HttpPost]
    public async Task<ActionResult<Copy>> CreateCopy(Copy copy)
    {
        var book = await _context.Books.FindAsync(copy.BookId);
        if (book == null)
            return BadRequest();

        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copy);
    }

    // DELETE /copies/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy == null)
            return NotFound();

        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
