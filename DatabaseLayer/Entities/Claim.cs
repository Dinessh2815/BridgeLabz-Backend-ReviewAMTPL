using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLayer.Entities
{
    public class Claim
    {
        public int ClaimId { get; set; }
        public int PolicyId { get; set; }
        public float ClaimAmount { get; set; }
        public DateOnly ClaimDate { get; set; }
        public string Status { get; set; } // Submitted, Approved, Rejected
    }
}
