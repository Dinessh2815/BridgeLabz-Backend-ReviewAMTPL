using Microsoft.AspNetCore.Mvc;
using BusinessLayer.Interfaces;
using DatabaseLayer.Entities;

namespace Controllers
{
    [ApiController]
    [Route("claim")]
    public class ClaimEligibilityController : ControllerBase
    {
        private readonly IClaimService _service;
        public ClaimEligibilityController(IClaimService service)
        {
            _service = service;
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitClaim(int policyId, float claimAmount, DateOnly claimDate)
        {
            try
            {
                var result = await _service.SubmitClaim(policyId, claimAmount, claimDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("approve/{claimId}")]
        public async Task<IActionResult> ApproveClaim(int claimId)
        {
            try
            {
                var result = await _service.ApproveClaim(claimId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("reject/{claimId}")]
        public async Task<IActionResult> RejectClaim(int claimId)
        {
            try
            {
                var result = await _service.RejectClaim(claimId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("policy/{policyId}")]
        public async Task<IActionResult> GetPolicyById(int policyId)
        {
            try
            {
                var policy = await _service.GetPolicyById(policyId);
                if (policy == null)
                {
                    return NotFound("Policy not found");
                }
                return Ok(policy);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}