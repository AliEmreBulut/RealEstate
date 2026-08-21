using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;

namespace RealEstate_Dapper_Api.Repositories.PropertyRequestRepository
{
    public interface IPropertyRequestRepository
    {
        Task<bool> CreatePropertyRequestAsync(CreatePropertyRequestDto createPropertyRequestDto);
        Task<List<ResultPropertyRequestDto>> GetAllPropertyRequestAsync();
        Task<GetPropertyRequestByIdDto?> GetPropertyRequestByIdAsync(int id);
        Task DeletePropertyRequestAsync(int id);
        Task<List<ResultPropertyRequestDto>> GetPropertyRequestByUserIdAsync(int userId);
        Task<List<ResultPropertyRequestDto>> GetAssignedToAgentAsync(int agentId);
        Task AssignAsync(int id, AssignPropertyRequestDto dto, int adminId);
        Task UpdateProgressAsync(int id, UpdatePropertyRequestProgressDto dto, int actorId, bool isAdmin);
        Task SubmitForApprovalAsync(int id, int agentId);
        Task CancelByUserAsync(int id, int userId);
    }
}
