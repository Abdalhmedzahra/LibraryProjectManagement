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
    public class LoansController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LoansController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Loans.View)]
        public async Task<IActionResult> GetAll()
        {
            var loans = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .ToListAsync();
            return Ok(loans);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Loans.Create)]
        public async Task<IActionResult> Create(Loan model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var book = await _context.Books.FindAsync(model.BookId);
            if (book == null || book.AvailableCopies <= 0)
                return BadRequest("Book not available");

            book.AvailableCopies--;
            _context.Loans.Add(model);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = model.Id }, model);
        }

        [HttpPost("return/{id}")]
        [Authorize(Policy = Permissions.Loans.Return)]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null) return NotFound();
            if (loan.ReturnDate != null) return BadRequest("Book already returned");

            loan.ReturnDate = DateTime.Now;
            loan.Status = "Returned";
            loan.Book.AvailableCopies++;

            await _context.SaveChangesAsync();
            return Ok(loan);
        }
    }
}
