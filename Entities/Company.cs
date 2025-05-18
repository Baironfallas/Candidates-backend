using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Company
    {
        [Key]
        public int CompanyId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Website { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        public virtual ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();

    }
}
