using OmidTaskProject.Application.DTOs;

namespace OmidTaskProject.Application.Interfaces;

public interface IMerchantService
{
    Task<MerchantDto> CreateMerchantAsync(CreateMerchantDto dto);
    Task<IEnumerable<MerchantDto>> GetMerchantsAsync();
    Task<MerchantDto?> GetMerchantByIdAsync(Guid id);
    Task<bool> DeleteMerchantAsync(Guid id);

    Task<MerchantApiKeyDto> CreateApiKeyAsync(CreateMerchantApiKeyDto dto);
    Task<IEnumerable<MerchantApiKeyDto>> GetApiKeysAsync(Guid merchantId);
    Task<bool> DeleteApiKeyAsync(Guid apiKeyId);

    Task AssignMerchantToCategory(Guid merchantId, Guid categoryId, int priority);
    Task<IEnumerable<MerchantCategoryDto>> GetMerchantCategories(Guid merchantId);
}
