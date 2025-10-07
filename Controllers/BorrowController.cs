using Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowController : ControllerBase
    {
        private readonly LibraryContext _ctx;
        public BorrowController(LibraryContext ctx) => _ctx = ctx;

        [HttpPost("borrow")]
        public async Task<IActionResult> BorrowBook([FromBody] BorrowRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var member = await _ctx.Members.FindAsync(dto.MemberId);
            if (member == null) return NotFound(new { message = "Member not found" });

            var book = await _ctx.Books.FindAsync(dto.BookId);
            if (book == null) return NotFound(new { message = "Book not found" });

            if (book.AvailableCopies <= 0)
                return BadRequest(new { message = "No copies available" });

            book.AvailableCopies -= 1;
            var record = new BorrowRecord
            {
                MemberId = dto.MemberId,
                BookId = dto.BookId,
                BorrowDate = DateTime.UtcNow,
                IsReturned = false
            };

            _ctx.BorrowRecords.Add(record);
            await _ctx.SaveChangesAsync();

            return Ok(new { message = "Book borrowed", borrowId = record.BorrowRecordId });
        }

        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook([FromBody] ReturnRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var record = await _ctx.BorrowRecords.FindAsync(dto.BorrowId);
            if (record == null) return NotFound(new { message = "Borrow record not found" });
            if (record.IsReturned) return BadRequest(new { message = "Book already returned" });

            record.IsReturned = true;
            record.ReturnDate = DateTime.UtcNow;

            var book = await _ctx.Books.FindAsync(record.BookId);
            if (book != null) book.AvailableCopies += 1;

            await _ctx.SaveChangesAsync();
            return Ok(new { message = "Book returned" });
        }

        [HttpGet("members/{memberId:int}/borrowed")]
        public async Task<IActionResult> GetBorrowedByMember(int memberId)
        {
            var res = await _ctx.BorrowRecords
                .Where(br => br.MemberId == memberId && !br.IsReturned)
                .Include(br => br.Book)
                .Select(br => new {
                    br.BorrowRecordId,
                    br.BookId,
                    BookTitle = br.Book.Title,
                    br.BorrowDate
                })
                .ToListAsync();

            return Ok(res);
        }
    }
}
