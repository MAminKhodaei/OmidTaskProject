using OmidTaskProject.Core.Entities;
using System.ComponentModel.DataAnnotations;

namespace OmidTaskProject.Application.DTOs;

public class RequestDto
{
    public Guid Id { get; set; }
    public Guid MerchantId { get; set; }
    public Guid RequestTypeId { get; set; }
    public string RequestTypeName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ScheduledFor { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Description { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public Dictionary<string, MetadataValue> Metadata { get; set; } = new();

    public List<RequestEventDto> Events { get; set; } = new();
}
public class CreateRequestDto
{
    [Required]
    public Guid MerchantId { get; set; }

    [Required]
    public Guid RequestTypeId { get; set; }

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime? ScheduledFor { get; set; }

    public Dictionary<string, MetadataValue>? Metadata { get; set; }
}
public class RequestEventDto
{
    public Guid Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string Description { get; set; } = string.Empty;
}