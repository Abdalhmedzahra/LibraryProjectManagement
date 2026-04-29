using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Book
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string? Title { get; set; }

        [Required, MaxLength(200)]
        public string? Author { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        public int PublishYear { get; set; }

        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }

        public string? Description { get; set; }

        public ICollection<Loan>? Loans { get; set; }
    }
}