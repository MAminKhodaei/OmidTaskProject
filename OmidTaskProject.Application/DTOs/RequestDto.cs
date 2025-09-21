using OmidTaskProject.Core.Entities;

namespace OmidTaskProject.Application.DTOs;

public class RequestDto
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public Guid RequestTypeId { get; set; }
    public string RequestTypeName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? ScheduledFor { get; set; }
    public string Content { get; set; } = null!;
    public RequestStatus Status { get; set; }
    public string? Description { get; set; }
    public Dictionary<string, MetadataValue> Metadata { get; set; } = new();
}
public class CreateRequestDto
{
    public Guid MerchantId { get; set; }
    public Guid RequestTypeId { get; set; }
    public DateTime? ScheduledFor { get; set; }
    public string Content { get; set; } = null!;
    public Dictionary<string, MetadataValue>? Metadata { get; set; }
}
