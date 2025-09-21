namespace OmidTaskProject.Application.DTOs;

public class MerchantApiKeyDto
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public string AccessKey { get; set; } = null!;
    public string UniqueTitle { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastAccessAt { get; set; }
}

public class CreateMerchantApiKeyDto
{
    public Guid MerchantId { get; set; }
    public string UniqueTitle { get; set; } = null!;
}
