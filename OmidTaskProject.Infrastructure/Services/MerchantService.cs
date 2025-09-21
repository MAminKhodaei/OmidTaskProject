using Microsoft.EntityFrameworkCore;
using OmidTaskProject.Application.DTOs;
using OmidTaskProject.Application.Interfaces;
using OmidTaskProject.Core.Entities;
using OmidTaskProject.Infrastructure.Data;

namespace OmidTaskProject.Infrastructure.Services;

public class MerchantService : IMerchantService
{
    private readonly OmidTaskDbContext _db;

    public MerchantService(OmidTaskDbContext db)
    {
        _db = db;
    }

    #region Merchant

    public async Task<MerchantDto> CreateMerchantAsync(CreateMerchantDto dto)
    {
        var merchant = new Merchant
        {
            Title = dto.Title,
            Website = dto.Website,
            GeoLocation = dto.GeoLocation,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address
        };

        _db.Merchants.Add(merchant);
        await _db.SaveChangesAsync();

        return await GetMerchantByIdAsync(merchant.Id);
    }

    public async Task<IEnumerable<MerchantDto>> GetMerchantsAsync()
    {
        var merchants = await _db.Merchants
            .Include(m => m.ApiKeys)
            .Include(m => m.MerchantCategories)
            .ThenInclude(mc => mc.Category)
            .ToListAsync();

        return merchants.Select(MapMerchantToDto);
    }

    public async Task<MerchantDto?> GetMerchantByIdAsync(Guid id)
    {
        var merchant = await _db.Merchants
            .Include(m => m.ApiKeys)
            .Include(m => m.MerchantCategories)
            .ThenInclude(mc => mc.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        return merchant == null ? null : MapMerchantToDto(merchant);
    }

    public async Task<bool> DeleteMerchantAsync(Guid id)
    {
        var merchant = await _db.Merchants.FindAsync(id);
        if (merchant == null) return false;

        _db.Merchants.Remove(merchant);
        await _db.SaveChangesAsync();
        return true;
    }

    #endregion

    #region MerchantApiKey

    public async Task<MerchantApiKeyDto> CreateApiKeyAsync(CreateMerchantApiKeyDto dto)
    {
        var apiKey = new MerchantApiKey
        {
            MerchantId = dto.MerchantId,
            AccessKey = Guid.NewGuid().ToString("N"),
            UniqueTitle = dto.UniqueTitle,
            CreatedAt = DateTime.UtcNow
        };

        _db.MerchantApiKeys.Add(apiKey);
        await _db.SaveChangesAsync();

        return new MerchantApiKeyDto
        {
            Id = apiKey.Id,
            MerchantId = apiKey.MerchantId,
            AccessKey = apiKey.AccessKey,
            UniqueTitle = apiKey.UniqueTitle,
            CreatedAt = apiKey.CreatedAt,
            LastAccessAt = apiKey.LastAccessAt
        };
    }

    public async Task<IEnumerable<MerchantApiKeyDto>> GetApiKeysAsync(Guid merchantId)
    {
        return await _db.MerchantApiKeys
            .Where(k => k.MerchantId == merchantId)
            .Select(k => new MerchantApiKeyDto
            {
                Id = k.Id,
                MerchantId = k.MerchantId,
                AccessKey = k.AccessKey,
                UniqueTitle = k.UniqueTitle,
                CreatedAt = k.CreatedAt,
                LastAccessAt = k.LastAccessAt
            }).ToListAsync();
    }

    public async Task<bool> DeleteApiKeyAsync(Guid apiKeyId)
    {
        var apiKey = await _db.MerchantApiKeys.FindAsync(apiKeyId);
        if (apiKey == null) return false;

        _db.MerchantApiKeys.Remove(apiKey);
        await _db.SaveChangesAsync();
        return true;
    }

    #endregion

    #region MerchantCategory

    public async Task AssignMerchantToCategory(Guid merchantId, Guid categoryId, int priority)
    {
        var existing = await _db.MerchantCategories
            .FirstOrDefaultAsync(mc => mc.MerchantId == merchantId && mc.CategoryId == categoryId);

        if (existing != null)
        {
            existing.Priority = priority;
        }
        else
        {
            _db.MerchantCategories.Add(new MerchantCategory
            {
                MerchantId = merchantId,
                CategoryId = categoryId,
                Priority = priority
            });
        }

        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<MerchantCategoryDto>> GetMerchantCategories(Guid merchantId)
    {
        var categories = await _db.MerchantCategories
            .Where(mc => mc.MerchantId == merchantId)
            .Include(mc => mc.Category)
            .ToListAsync();

        return categories.Select(c => new MerchantCategoryDto
        {
            Id = c.CategoryId,
            Title = c.Category.Title
        });
    }

    #endregion

    #region Mapping

    private static MerchantDto MapMerchantToDto(Merchant m)
    {
        return new MerchantDto
        {
            Id = m.Id,
            Title = m.Title,
            Website = m.Website,
            GeoLocation = m.GeoLocation,
            PhoneNumber = m.PhoneNumber,
            Address = m.Address,
            ApiKeys = m.ApiKeys.Select(k => new MerchantApiKeyDto
            {
                Id = k.Id,
                MerchantId = k.MerchantId,
                AccessKey = k.AccessKey,
                UniqueTitle = k.UniqueTitle,
                CreatedAt = k.CreatedAt,
                LastAccessAt = k.LastAccessAt
            }).ToList(),
            Categories = m.MerchantCategories.Select(mc => new MerchantCategoryDto
            {
                Id = mc.CategoryId,
                Title = mc.Category.Title
            }).ToList()
        };
    }

    #endregion
}
