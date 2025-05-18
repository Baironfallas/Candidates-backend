using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Hability
    {
        [Key]
        public int HabilityId { get; set; }
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<UserHability> UserHabilities { get; set; } = new List<UserHability>();
        public virtual ICollection<JobOfferHability> JobOfferHabilities { get; set; } = new List<JobOfferHability>();
    }
}
