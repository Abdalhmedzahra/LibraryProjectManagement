using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;

namespace Domain.LoanDto
{

        public class LoanUpdateDto
        {
            [Required]
            public int Id { get; set; }

            [Required]
            public DateTime DueDate { get; set; }

            public string Status { get; set; }

             
        }

}
