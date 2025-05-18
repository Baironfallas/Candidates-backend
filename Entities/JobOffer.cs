using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Entities
{
    public class JobOffer
    {
        [Key] 
        public int JobOfferId { get; set; }

        [Required]
        public string Position { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;

        public int CompanyId { get; set; }
        public virtual Company? Companies { get; set; }


        public virtual ICollection<JobOfferHability> JobOfferHabilities { get; set; } = new List<JobOfferHability>();
        public virtual ICollection<UserJobOffer> UserJobOffers { get; set; } = new List<UserJobOffer>();
    }
}
