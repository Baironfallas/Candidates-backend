using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dtos.jobOffer
{
    public class JobOfferResponseDto
    {
        public int JobOfferId { get; set; }
        public string Position { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;

        public List<string> abilities { get; set; } = new();
    }
}
