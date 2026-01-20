using DatabaseLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLayer.Repositories.Interfaces
{
    public interface IClaimRepository
    {
        Task<Policy> GetPolicyByIdAsync(int policyId);
        Task<bool> IsClaimEligibleAsync(int policyId, float claimAmount, DateOnly claimDate);

        Task AddClaimAsync(int PolicyId, float ClaimAmount, DateOnly ClaimDate);

        Task ApproveClaimAsync(int claimId);

        Task RejectClaimAsync(int claimId);

    }
}
