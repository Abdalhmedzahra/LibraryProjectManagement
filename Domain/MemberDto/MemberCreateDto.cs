using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Domain.MemberDto
{
    using System.ComponentModel.DataAnnotations;

   
        public class MemberCreateDto
        {
            [Required, MaxLength(200)]
            public string FullName { get; set; }

            [MaxLength(50)]
            public string Phone { get; set; }

            [MaxLength(100)]
            [EmailAddress]
            public string Email { get; set; }
        
        }

}
