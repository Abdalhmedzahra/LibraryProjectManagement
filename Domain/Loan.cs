using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Loan
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        public int BookId { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; } = "OnLoan"; // OnLoan, Returned, Late

        [ForeignKey(nameof(MemberId))]
        public Member? Member { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book? Book { get; set; }
    }
}
