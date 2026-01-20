using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLayer.Dtos
{
    public class PolicySummaryDto
    {
        public int PolicyNumber { get; set; }

        public float CoverageAmount { get; set; }

        public float TotalClaimedAmount { get; set; }

        public float remainingCoverage
        {
            get
            {
                return CoverageAmount - TotalClaimedAmount;
            }
        }
    }
}
