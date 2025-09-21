using System.ComponentModel.DataAnnotations;

namespace OmidTaskProject.Core.Entities;

public class MerchantApiKey
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();


    [Required]
    public Guid MerchantId { get; set; }
    public Merchant Merchant { get; set; } = null!;

    [Required]
    [MaxLength(400)]
    public string AccessKey { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastAccessAt { get; set; }

    [Required]
    [MaxLength(250)]
    public string UniqueTitle { get; set; } = null!;
}
