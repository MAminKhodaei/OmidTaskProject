namespace OmidTaskProject.Core.Entities;

    public class MerchantCategory
    {
        public Guid MerchantId { get; set; }
        public Merchant Merchant { get; set; } = null!;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int Priority { get; set; }
    }


