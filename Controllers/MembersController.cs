using Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly LibraryContext _ctx;
        public MembersController(LibraryContext ctx) => _ctx = ctx;

        [HttpPost]
        public async Task<IActionResult> AddMember([FromBody] CreateMemberDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (await _ctx.Members.AnyAsync(m => m.Email == dto.Email))
                return Conflict(new { message = "Email already registered" });

            var member = new Member
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone
            };

            _ctx.Members.Add(member);
            await _ctx.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = member.MemberId }, member);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var m = await _ctx.Members.FindAsync(id);
            if (m == null) return NotFound();
            return Ok(m);
        }
    }
}
