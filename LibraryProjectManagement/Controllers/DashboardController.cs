using Data;
using Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace LibraryProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Permissions.Dashboard.View)]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Reports.View)]
        public async Task<IActionResult> GetDashboard()
        {
            var totalBooks = await _context.Books.CountAsync();
            var totalMembers = await _context.Members.CountAsync();
            var totalLoans = await _context.Loans.CountAsync();

            var activeLoans = await _context.Loans
                .CountAsync(l => l.ReturnDate == null);

            var lateLoans = await _context.Loans
                .CountAsync(l =>
                    l.ReturnDate == null &&
                    l.DueDate < DateTime.Now);

            var unavailableBooks = await _context.Books
                .CountAsync(b => b.AvailableCopies == 0);

            var lastLoans = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .OrderByDescending(l => l.LoanDate)
                .Take(5)
                .Select(l => new
                {
                    l.Id,
                    Book = l.Book.Title,
                    Member = l.Member.FullName,
                    l.LoanDate,
                    l.DueDate,
                    l.Status
                })
                .ToListAsync();

            return Ok(new
            {
                totalBooks,
                totalMembers,
                totalLoans,
                activeLoans,
                lateLoans,
                unavailableBooks,
                lastLoans
            });
        }
    }
}
