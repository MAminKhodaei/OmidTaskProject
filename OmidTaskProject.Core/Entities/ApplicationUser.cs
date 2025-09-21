using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace OmidTaskProject.Core.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    [MaxLength(250)]
    public string? FullName { get; set; }
    public Guid? MerchantId { get; set; }
    public Merchant? Merchant { get; set; }
}
