using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OmidTaskProject.Application.DTOs;
using OmidTaskProject.Application.Interfaces;

namespace OmidTaskProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "System")]
    public class MerchantController : ControllerBase
    {
        private readonly IMerchantService _merchantService;

        public MerchantController(IMerchantService merchantService)
        {
            _merchantService = merchantService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateMerchantDto dto)
        {
            var merchant = await _merchantService.CreateMerchantAsync(dto);
            return Ok(merchant);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var merchants = await _merchantService.GetMerchantsAsync();
            return Ok(merchants);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var merchant = await _merchantService.GetMerchantByIdAsync(id);
            return merchant == null ? NotFound() : Ok(merchant);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _merchantService.DeleteMerchantAsync(id);
            return success ? Ok() : NotFound();
        }

        // ---------- API KEYS ------------

        [HttpPost("{merchantId}/apikeys")]
        public async Task<IActionResult> CreateApiKey(Guid merchantId, [FromBody] string title)
        {
            var key = await _merchantService.CreateApiKeyAsync(new CreateMerchantApiKeyDto
            {
                MerchantId = merchantId,
                UniqueTitle = title
            });
            return Ok(key);
        }

        [HttpGet("{merchantId}/apikeys")]
        public async Task<IActionResult> GetApiKeys(Guid merchantId)
        {
            var keys = await _merchantService.GetApiKeysAsync(merchantId);
            return Ok(keys);
        }

        [HttpDelete("apikeys/{apiKeyId}")]
        public async Task<IActionResult> DeleteApiKey(Guid apiKeyId)
        {
            var success = await _merchantService.DeleteApiKeyAsync(apiKeyId);
            return success ? Ok() : NotFound();
        }
    }
}
