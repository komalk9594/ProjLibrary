using Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _ctx;
        public BooksController(LibraryContext ctx) => _ctx = ctx;

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] CreateBookDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (await _ctx.Books.AnyAsync(b => b.ISBN == dto.ISBN))
                return Conflict(new { message = "ISBN already exists" });

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                ISBN = dto.ISBN,
                PublishedYear = dto.PublishedYear,
                AvailableCopies = dto.AvailableCopies
            };

            _ctx.Books.Add(book);
            await _ctx.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = book.BookId }, book);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _ctx.Books
                .Select(b => new {
                    b.BookId,
                    b.Title,
                    b.Author,
                    b.ISBN,
                    b.PublishedYear,
                    b.AvailableCopies,
                    Availability = b.AvailableCopies > 0 ? "Available" : "Not Available"
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _ctx.Books.FindAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }
    }
}
