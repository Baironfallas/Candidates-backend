using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dtos.company
{
    public class CreateCompanyDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Website { get; set; } = string.Empty;
        
        [Required]
        public string Email { get; set; } = string.Empty;
    }
}
