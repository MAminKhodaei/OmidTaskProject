using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OmidTaskProject.Application.DTOs;
using OmidTaskProject.Application.Interfaces;
using OmidTaskProject.Core.Entities;
using OmidTaskProject.Infrastructure.Data;

namespace OmidTaskProject.Infrastructure.Services;

public class RequestService : IRequestService
{
    private readonly OmidTaskDbContext _db;

    public RequestService(OmidTaskDbContext db)
    {
        _db = db;
    }

    public async Task<RequestDto> CreateRequestAsync(CreateRequestDto dto, string userId)
    {
        var request = new Request
        {
            Id = Guid.NewGuid(),
            MerchantId = dto.MerchantId,
            RequestTypeId = dto.RequestTypeId,
            Content = dto.Content,
            ScheduledFor = dto.ScheduledFor,
            Status = RequestStatus.Pending,
            Metadata = dto.Metadata ?? new Dictionary<string, MetadataValue>()
        };

        // تبدیل Metadata به JSON
        request.MetadataJson = JsonConvert.SerializeObject(request.Metadata);

        _db.Requests.Add(request);
        await _db.SaveChangesAsync();

        // Mapping به DTO
        return new RequestDto
        {
            Id = request.Id,
            MerchantId = request.MerchantId,
            RequestTypeId = request.RequestTypeId,
            RequestTypeName = (await _db.RequestTypes.FindAsync(request.RequestTypeId))?.Name ?? "",
            CreatedAt = request.CreatedAt,
            ScheduledFor = request.ScheduledFor,
            Content = request.Content,
            Status = request.Status,
            Description = request.Description,
            Metadata = request.Metadata
        };
    }

    public async Task<RequestDto?> GetRequestByIdAsync(Guid id)
    {
        var request = await _db.Requests
            .Include(r => r.RequestType)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request == null) return null;

        // Metadata از JSON خوانده شود
        if (!string.IsNullOrEmpty(request.MetadataJson))
        {
            request.Metadata = JsonConvert.DeserializeObject<Dictionary<string, MetadataValue>>(request.MetadataJson)
                               ?? new Dictionary<string, MetadataValue>();
        }

        return new RequestDto
        {
            Id = request.Id,
            MerchantId = request.MerchantId,
            RequestTypeId = request.RequestTypeId,
            RequestTypeName = request.RequestType.Name,
            CreatedAt = request.CreatedAt,
            ScheduledFor = request.ScheduledFor,
            Content = request.Content,
            Status = request.Status,
            Description = request.Description,
            Metadata = request.Metadata
        };
    }

    public async Task<IEnumerable<RequestDto>> GetRequestsAsync(Guid merchantId)
    {
        var requests = await _db.Requests
            .Include(r => r.RequestType)
            .Where(r => r.MerchantId == merchantId)
            .ToListAsync();

        foreach (var r in requests)
        {
            if (!string.IsNullOrEmpty(r.MetadataJson))
            {
                r.Metadata = JsonConvert.DeserializeObject<Dictionary<string, MetadataValue>>(r.MetadataJson)
                             ?? new Dictionary<string, MetadataValue>();
            }
        }

        return requests.Select(r => new RequestDto
        {
            Id = r.Id,
            MerchantId = r.MerchantId,
            RequestTypeId = r.RequestTypeId,
            RequestTypeName = r.RequestType.Name,
            CreatedAt = r.CreatedAt,
            ScheduledFor = r.ScheduledFor,
            Content = r.Content,
            Status = r.Status,
            Description = r.Description,
            Metadata = r.Metadata
        });
    }

    public async Task<bool> CancelRequestAsync(Guid id, string reason)
    {
        var request = await _db.Requests.FindAsync(id);
        if (request == null) return false;

        request.Status = RequestStatus.Cancelled;
        request.Description = reason;
        request.MetadataJson = JsonConvert.SerializeObject(request.Metadata);

        _db.Requests.Update(request);
        await _db.SaveChangesAsync();
        return true;
    }
}
