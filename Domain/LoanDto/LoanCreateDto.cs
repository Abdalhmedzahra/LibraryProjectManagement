using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
namespace Domain.LoanDto
{


        public class LoanCreateDto
        {
            [Required]
            public int MemberId { get; set; }

            [Required]
            public int BookId { get; set; }

        [Required]
        public string LoanDate { get; set; }

        [Required]
        public string DueDate { get; set; }
    }

}
