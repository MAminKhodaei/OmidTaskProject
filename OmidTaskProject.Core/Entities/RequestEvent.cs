using System.ComponentModel.DataAnnotations;

namespace OmidTaskProject.Core.Entities;

public class RequestEvent
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid RequestId { get; set; }
    public Request Request { get; set; } = null!;
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = null!;
}
