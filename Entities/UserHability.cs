using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class UserHability
    {
        
        
            public int UserId { get; set; }
            public virtual User? User { get; set; }

            public int HabilityId { get; set; }
            public virtual Hability? Hability { get; set; }
        
    }
}
