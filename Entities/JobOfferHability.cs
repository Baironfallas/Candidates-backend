using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class JobOfferHability
    {
        public int HabilityId { get; set; }
        public virtual Hability? Hability { get; set; }

        public int JobOfferId { get; set; }
        public virtual JobOffer? JobOffer { get; set; }
    }
}
