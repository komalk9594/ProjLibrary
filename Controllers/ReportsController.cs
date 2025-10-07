using Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly LibraryContext _ctx;
        public ReportsController(LibraryContext ctx) => _ctx = ctx;

        [HttpGet("top-borrowed")]
        public async Task<IActionResult> TopBorrowed()
        {
            var top = await _ctx.BorrowRecords
                .GroupBy(br => br.BookId)
                .Select(g => new { BookId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .Join(_ctx.Books, g => g.BookId, b => b.BookId, (g, b) => new { b.BookId, b.Title, g.Count })
                .ToListAsync();

            return Ok(top);
        }

        [HttpGet("overdue")]
        public async Task<IActionResult> Overdue()
        {
            var overdue = await _ctx.BorrowRecords
                .Where(br => !br.IsReturned && br.BorrowDate.AddDays(14) < DateTime.UtcNow)
                .Include(br => br.Book)
                .Include(br => br.Member)
                .Select(br => new {
                    br.BorrowRecordId,
                    br.BorrowDate,
                    BookTitle = br.Book.Title,
                    MemberName = br.Member.Name,
                    MemberEmail = br.Member.Email
                })
                .ToListAsync();

            return Ok(overdue);
        }
    }
}
