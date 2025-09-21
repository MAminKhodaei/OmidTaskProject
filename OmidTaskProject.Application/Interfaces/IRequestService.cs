using OmidTaskProject.Application.DTOs;

namespace OmidTaskProject.Application.Interfaces
{
    public interface IRequestService
    {
        Task<RequestDto> CreateRequestAsync(CreateRequestDto dto, string userId);
        Task<RequestDto?> GetRequestByIdAsync(Guid id);
        Task<IEnumerable<RequestDto>> GetRequestsAsync(Guid merchantId);
        Task<bool> CancelRequestAsync(Guid id, string reason);
    }
}
