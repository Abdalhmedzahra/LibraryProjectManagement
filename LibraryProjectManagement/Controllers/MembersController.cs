using Data;
using Domain;
using Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
        public async Task<IActionResult> Create(Member model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Members.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = model.Id }, model);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Members.Edit)]
        public async Task<IActionResult> Update(int id, Member model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete]
        [Authorize(Policy = Permissions.Members.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return NotFound();

            member.IsActive = false;
            _context.Members.Update(member);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}   
