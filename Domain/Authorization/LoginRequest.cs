using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    using System.ComponentModel.DataAnnotations;

    namespace LibraryProjectManagement.Models.Auth
    {
        public class LoginRequest
        {
            [Required]
            public string UserName { get; set; }

            [Required]
            public string Password { get; set; }
        }
    }
}
