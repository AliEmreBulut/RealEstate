using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;

namespace RealEstate_Dapper_UI.Areas.EstateAgent.Models;

public sealed class AgentDashboardViewModel
{
    public List<ResultProductAdvertListWithCategoryByEmployeeDto> Products { get; set; } = new();
    public List<ResultPropertyRequestDto> Requests { get; set; } = new();
    public string? ErrorMessage { get; set; }
    public int TotalProducts => Products.Count;
    public int PublishedProducts => Products.Count(x => x.IsApproved);
    public int DraftProducts => Products.Count(x => !x.IsApproved);
    public int ActiveRequests => Requests.Count(x => x.Status is not ("Published" or "Rejected" or "Cancelled"));
    public int AwaitingContact => Requests.Count(x => x.Status is "Assigned" or "ContactAttempted");
    public int UpdatedToday => Requests.Count(x => x.LastStatusAt?.Date == DateTime.UtcNow.Date);
    public IEnumerable<ResultPropertyRequestDto> RecentRequests => Requests.OrderByDescending(x => x.LastStatusAt ?? x.AssignedAt ?? x.RequestDate).Take(5);
    public IEnumerable<ResultProductAdvertListWithCategoryByEmployeeDto> RecentProducts => Products.OrderByDescending(x => x.CreatedDate).Take(5);
}
