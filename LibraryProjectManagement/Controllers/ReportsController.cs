using ClosedXML.Excel;
using Data;
using Domain.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;

namespace LibraryProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 📊 Export Loans to Excel
        [HttpGet("loans/excel")]
        [Authorize(Policy = Permissions.Reports.ExportExcel)]
        public async Task<IActionResult> ExportLoansToExcel()
        {
            var loans = await _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Loans");

            worksheet.Cell(1, 1).Value = "Book";
            worksheet.Cell(1, 2).Value = "Member";
            worksheet.Cell(1, 3).Value = "Loan Date";
            worksheet.Cell(1, 4).Value = "Due Date";
            worksheet.Cell(1, 5).Value = "Return Date";
            worksheet.Cell(1, 6).Value = "Status";

            int row = 2;
            foreach (var loan in loans)
            {
                worksheet.Cell(row, 1).Value = loan.Book.Title;
                worksheet.Cell(row, 2).Value = loan.Member.FullName;
                worksheet.Cell(row, 3).Value = loan.LoanDate;
                worksheet.Cell(row, 4).Value = loan.DueDate;
                worksheet.Cell(row, 5).Value = loan.ReturnDate;
                worksheet.Cell(row, 6).Value = loan.Status;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "LoansReport.xlsx");
        }
    

[HttpGet("loans/late/pdf")]
[Authorize(Policy = Permissions.Reports.ExportPdf)]
public async Task<IActionResult> ExportLateLoansToPdf()
{
    var lateLoans = await _context.Loans
        .Include(l => l.Book)
        .Include(l => l.Member)
        .Where(l => l.ReturnDate == null && l.DueDate < DateTime.Now)
        .ToListAsync();

    var document = QuestPDF.Fluent.Document.Create(container =>
    {
        container.Page(page =>
        {
            page.Margin(30);
            page.Header().Text("Late Loans Report")
                .FontSize(20).Bold();

            page.Content().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                table.Header(header =>
                {
                    header.Cell().Text("Book").Bold();
                    header.Cell().Text("Member").Bold();
                    header.Cell().Text("Due Date").Bold();
                });

                foreach (var loan in lateLoans)
                {
                    table.Cell().Text(loan.Book.Title);
                    table.Cell().Text(loan.Member.FullName);
                    table.Cell().Text(loan.DueDate.ToShortDateString());
                }
            });
        });
    });

    var pdf = document.GeneratePdf();
    return File(pdf, "application/pdf", "LateLoansReport.pdf");
}
    }
}

