using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Reports
{
    public class LoanReportDto
    {
        public string Book { get; set; } = "";
        public string Member { get; set; } = "";
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "";
    }
}

