using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Domain.MemberDto
{
   
        public class MemberUpdateDto
        {
            [Required]
            public int Id { get; set; }

            [Required, MaxLength(200)]
            public string FullName { get; set; }

            [MaxLength(50)]
            public string Phone { get; set; }

            [MaxLength(100)]
            [EmailAddress]
            public string Email { get; set; }

            public bool IsActive { get; set; }
        }
    

}
