using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLayer.Entities;
using DatabaseLayer.InsuranceClaimDbContext;
using DatabaseLayer.Repositories.Interfaces;

namespace DatabaseLayer.Repositories.Implementations
{
    public class ClaimRepository
    {
        private readonly InsuranceDbContext _dbContext;
        private readonly IClaimRepository _claimRepository;

        public ClaimRepository(InsuranceDbContext dbContext, IClaimRepository claimRepository)
        {
            _dbContext = dbContext;
            _claimRepository = claimRepository;
        }

        public async Task<Policy> GetPolicyByIdAsync(int policyId)
        {
            var policy = await _dbContext.Policies.FindAsync(policyId);
            return policy;
        }

        public async Task<bool> IsClaimEligibleAsync(int policyId, float claimAmount, DateOnly claimDate)
        {
            var policy = await GetPolicyByIdAsync(policyId);
            if (policy == null || policy.status != "Active")
                return false;
            if (claimAmount > policy.CoverageAmount)
                return false;
            if (claimDate < policy.StartDate || claimDate > policy.EndDate)
                return false;
            return true;
        }

        public async Task AddClaimAsync(int PolicyId, float ClaimAmount, DateOnly ClaimDate)
        {
            await _dbContext.Claims.AddAsync(new Claim
            {
                PolicyId = PolicyId,
                ClaimAmount = ClaimAmount,
                ClaimDate = ClaimDate,
                Status = "Submitted"
            });
            await _dbContext.SaveChangesAsync();
        }

        public async Task ApproveClaimAsync(int claimId)
        {
            var claim = await _dbContext.Claims.FindAsync(claimId);
            if (claim == null)
                throw new Exception("Claim not found.");
            claim.Status = "Approved";
            await _dbContext.SaveChangesAsync();
        }

        public async Task RejectClaimAsync(int claimId)
        {
            var claim = await _dbContext.Claims.FindAsync(claimId);
            if (claim == null)
                throw new Exception("Claim not found.");
            claim.Status = "Rejected";
            await _dbContext.SaveChangesAsync();
        }



    }
}
