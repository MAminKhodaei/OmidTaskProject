using System.ComponentModel.DataAnnotations;

namespace OmidTaskProject.Core.Entities
{
    public class Category
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        public ICollection<MerchantCategory> MerchantCategories { get; set; } = new HashSet<MerchantCategory>();
    }
}
