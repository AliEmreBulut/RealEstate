using RealEstate_Dapper_Api.Dtos.PropertyRequestDtos;

namespace RealEstate_Dapper_Api.Repositories.PropertyRequestRepository
{
    public interface IPropertyRequestRepository
    {
        Task CreatePropertyRequestAsync(CreatePropertyRequestDto createPropertyRequestDto);
        Task<List<ResultPropertyRequestDto>> GetAllPropertyRequestAsync();
        Task<GetPropertyRequestByIdDto> GetPropertyRequestByIdAsync(int id);
        Task DeletePropertyRequestAsync(int id);
    }
}
