using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class UserJobOffer
    {
        public int UserId { get; set; }
        public virtual User? User { get; set; }

        public int JobOfferId { get; set; }
        public virtual JobOffer? JobOffer { get; set; }
    }

}
