using Data;
using Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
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
        public async Task<IActionResult> GetDashboard()
        {
            var totalBooks = await _context.Books.CountAsync();

            var totalMembers = await _context.Members
                .CountAsync(m => m.IsActive);

            var activeLoans = await _context.Loans
                .CountAsync(l => l.Status == "OnLoan");

            var lateLoans = await _context.Loans
                .CountAsync(l =>
                    l.Status == "OnLoan" &&
                    l.DueDate < DateTime.Now);

            return Ok(new
            {
                totalBooks,
                totalMembers,
                activeLoans,
                lateLoans
            });
        }
    }
}
