using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dtos.jobOffer
{
    public class JobOfferCreateDto
    {   
        [Required]
        public int CompanyId { get; set; }
        [Required]
        public string Position { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public List<int> abilityIds { get; set; } = new List<int>();
    }
}
