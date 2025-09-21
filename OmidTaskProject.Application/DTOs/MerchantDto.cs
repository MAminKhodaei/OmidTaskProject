namespace OmidTaskProject.Application.DTOs;

public class MerchantDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Website { get; set; }
    public string? GeoLocation { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }

    public ICollection<MerchantApiKeyDto> ApiKeys { get; set; } = new List<MerchantApiKeyDto>();
    public ICollection<MerchantCategoryDto> Categories { get; set; } = new List<MerchantCategoryDto>();
}

public class CreateMerchantDto
{
    public string Title { get; set; } = null!;
    public string? Website { get; set; }
    public string? GeoLocation { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}

public class MerchantCategoryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
}
