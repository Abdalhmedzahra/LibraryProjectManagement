using Data;
using Domain;
using Domain.Authorization;

using Domain.MemberDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MembersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Members.View)]
        public async Task<IActionResult> GetAll()
        {
            var members = await _context.Members.ToListAsync();
            return Ok(members);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Members.View)]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }

        
        [HttpPost]
        [Authorize(Policy = Permissions.Members.Create)]
        public async Task<IActionResult> Create(MemberCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var member = new Member
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                Email = dto.Email
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = member.Id }, member);
        }

       
        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Members.Edit)]
        public async Task<IActionResult> Update(int id, MemberUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            member.FullName = dto.FullName;
            member.Phone = dto.Phone;
            member.Email = dto.Email;
            member.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Members.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            member.IsActive = false;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
