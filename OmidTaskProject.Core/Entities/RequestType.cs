using System.ComponentModel.DataAnnotations;

namespace OmidTaskProject.Core.Entities;

public class RequestType
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();


    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = null!;


    [MaxLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;


    public ICollection<Request> Requests { get; set; } = new HashSet<Request>();
}
