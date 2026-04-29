using Data;
using Domain;
using Domain.Authorization;
using Domain.LoanDto;
using Microsoft.AspNetCore.Authorization;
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
                .Where(l => l.Status == "OnLoan")   // فقط المعارة
                .Select(l => new LoanListDto
                {
                    Id = l.Id,
                    MemberName = l.Member.FullName,
                    BookTitle = l.Book.Title,
                    LoanDate = l.LoanDate,
                    DueDate = l.DueDate,
                    Status = l.Status
                })
                .ToListAsync();

            return Ok(loans);
        }


        
        [HttpPost]
        [Authorize(Policy = Permissions.Loans.Create)]
        public async Task<IActionResult> Create(LoanCreateDto dto)
        {
            // if (!ModelState.IsValid)
            //     return BadRequest(ModelState);

            var book = await _context.Books.FindAsync(dto.BookId);
            if (book == null)
                return BadRequest("Book not found");

            var member = await _context.Members.FindAsync(dto.MemberId);
            if (member == null)
                return BadRequest("Book not found");

            var loan = new Loan
            {
                MemberId = dto.MemberId,
                BookId = dto.BookId,
                LoanDate = DateTime.Parse(dto.LoanDate),
                DueDate = DateTime.Parse(dto.DueDate),
                Status = "OnLoan"
            };

            book.AvailableCopies--;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            return Ok(new LoanResponseDto
            {
                Id = loan.Id,
                MemberId = loan.MemberId,
                BookId = loan.BookId,
                LoanDate = loan.LoanDate,
                DueDate = loan.DueDate,
                Status = loan.Status
            });
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Loans.View)]
        public async Task<IActionResult> GetById(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
                return NotFound();

            return Ok(loan);
        }

        
        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Loans.Edit)]
        public async Task<IActionResult> Update(int id, LoanUpdateDto dto)
        {
            if (id != dto.Id)
                return BadRequest("Id mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var loan = await _context.Loans.FindAsync(id);
            if (loan == null)
                return NotFound();

            loan.DueDate = dto.DueDate;

            if (!string.IsNullOrEmpty(dto.Status))
                loan.Status = dto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("return/{id}")]
        [Authorize(Policy = Permissions.Loans.Return)]
        public async Task<IActionResult> ReturnBook(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (loan == null)
                return NotFound();

            if (loan.ReturnDate != null)
                return BadRequest("Book already returned");

            loan.ReturnDate = DateTime.Now;
            loan.Status = "Returned";
            loan.Book.AvailableCopies++;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
