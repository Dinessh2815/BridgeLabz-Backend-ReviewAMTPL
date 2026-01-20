using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLayer.Entities;

namespace BusinessLayer.Interfaces
{
    public interface IClaimService
    {
        Task<string> SubmitClaim(int PolicyId, float ClaimAmount, DateOnly ClaimDate);
        Task<string> ApproveClaim(int claimId);
        Task<string> RejectClaim(int claimId);
        Task<Policy> GetPolicyById(int policyId);
    }
}
