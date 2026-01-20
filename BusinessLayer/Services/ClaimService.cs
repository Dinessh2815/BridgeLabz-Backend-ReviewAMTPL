using DatabaseLayer.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLayer.Entities;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BusinessLayer.Services
{
    public class ClaimService
    {
        private readonly IClaimRepository _claimRepository;

        public ClaimService(IClaimRepository claimRepository)
        {
            _claimRepository = claimRepository;
        }

        public async Task<Policy> GetPolicyById(int policyId)
        {
            return await _claimRepository.GetPolicyByIdAsync(policyId);

        }

        public async Task<string> SubmitClaim(int PolicyId, float ClaimAmount, DateOnly ClaimDate)
        {
            await _claimRepository.AddClaimAsync(PolicyId, ClaimAmount, ClaimDate);
            return ("Claim submitted successfully.");
        }

        public async Task<string> ApproveClaim(int claimId)
        {
            await _claimRepository.ApproveClaimAsync(claimId);
            return ("Claim approved successfully.");
        }

        public async Task<string> RejectClaim(int claimId)
        {
            await _claimRepository.RejectClaimAsync(claimId);
            return ("Claim rejected successfully.");
        }
    }
}
