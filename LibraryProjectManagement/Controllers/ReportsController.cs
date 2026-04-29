using ClosedXML.Excel;
using Data;
using Domain.Authorization;
using Domain.NewFolders;
using Domain.Reports;
using Microsoft.AspNetCore.Authorization;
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

        // ===============================
        // 🔍 Core Filter Logic
        // ===============================
        private async Task<List<LoanReportDto>> GetFilteredLoans(ReportFilterDto filter)
        {
            var query = _context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .AsQueryable();

            if (filter.FromDate.HasValue)
                query = query.Where(l => l.LoanDate >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(l => l.LoanDate <= filter.ToDate.Value);

            if (filter.MemberId.HasValue)
                query = query.Where(l => l.MemberId == filter.MemberId.Value);

            query = filter.ReportType switch
            {
                "Late" => query.Where(l =>
                    l.ReturnDate == null &&
                    l.DueDate < DateTime.Now),

                "Current" => query.Where(l =>
                    l.Status == "OnLoan"),

                _ => query // All
            };

            return await query
                .Select(l => new LoanReportDto
                {
                    Book = l.Book.Title,
                    Member = l.Member.FullName,
                    LoanDate = l.LoanDate,
                    DueDate = l.DueDate,
                    Status = l.Status
                })
                .ToListAsync();
        }

        // ===============================
        // 👁 View Report
        // ===============================
        [HttpPost("view")]
        [Authorize(Policy = Permissions.Reports.View)]
        public async Task<IActionResult> ViewReport([FromBody] ReportFilterDto filter)
        {
            var data = await GetFilteredLoans(filter);
            return Ok(data);
        }

        // ===============================
        // 📊 Export Excel
        // ===============================
        [HttpPost("export/excel")]
        [Authorize(Policy = Permissions.Reports.ExportExcel)]
        public async Task<IActionResult> ExportExcel([FromBody] ReportFilterDto filter)
        {
            var data = await GetFilteredLoans(filter);

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Loans Report");

            sheet.Cell(1, 1).Value = "Book";
            sheet.Cell(1, 2).Value = "Member";
            sheet.Cell(1, 3).Value = "Loan Date";
            sheet.Cell(1, 4).Value = "Due Date";
            sheet.Cell(1, 5).Value = "Status";

            int row = 2;
            foreach (var r in data)
            {
                sheet.Cell(row, 1).Value = r.Book;
                sheet.Cell(row, 2).Value = r.Member;
                sheet.Cell(row, 3).Value = r.LoanDate;
                sheet.Cell(row, 4).Value = r.DueDate;
                sheet.Cell(row, 5).Value = r.Status;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "LoansReport.xlsx"
            );
        }

      
        [HttpPost("export/pdf")]
        [Authorize(Policy = Permissions.Reports.ExportPdf)]
        public async Task<IActionResult> ExportPdf([FromBody] ReportFilterDto filter)
        {
           var data = await GetFilteredLoans(filter);

           var document = QuestPDF.Fluent.Document.Create(container =>
          {
             container.Page(page =>
          {
              page.Margin(30);

               page.Header()
              .Text("Library Loans Report")
             .FontSize(18)
              .Bold();

             page.Content().Table(table =>
             {
             table.ColumnsDefinition(c =>
               {
                c.RelativeColumn();
                c.RelativeColumn();
                c.RelativeColumn();
                  c.RelativeColumn();
               });

                table.Header(h =>
                  {
                h.Cell().Text("Book").Bold();
                h.Cell().Text("Member").Bold();
               h.Cell().Text("Loan Date").Bold();
               h.Cell().Text("Due Date").Bold();
                });

              foreach (var r in data)
             {
              table.Cell().Text(r.Book);
              table.Cell().Text(r.Member);
              table.Cell().Text(r.LoanDate.ToShortDateString());
            table.Cell().Text(r.DueDate.ToShortDateString());
             }
             });
             });
            });

            return File(
                document.GeneratePdf(),
                "application/pdf",
                "LoansReport.pdf"
            );
        }
    }
}
