using System.ComponentModel.DataAnnotations;

namespace OmidTaskProject.Core.Entities;

public class Merchant
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();


    [Required]
    [MaxLength(250)]
    public string Title { get; set; } = null!; 


    [MaxLength(500)]
    public string? Website { get; set; }


    /// </summary>
    [MaxLength(200)]
    public string? GeoLocation { get; set; }


    [MaxLength(50)]
    public string? PhoneNumber { get; set; }


    [MaxLength(1000)]
    public string? Address { get; set; }


    #region Navigation Properties
    public ICollection<MerchantApiKey> ApiKeys { get; set; } = new HashSet<MerchantApiKey>();
    public ICollection<MerchantCategory> MerchantCategories { get; set; } = new HashSet<MerchantCategory>();
    public ICollection<Request> Requests { get; set; } = new HashSet<Request>();
    #endregion
}
