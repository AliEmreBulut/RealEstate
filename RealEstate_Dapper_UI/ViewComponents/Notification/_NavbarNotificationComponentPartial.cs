using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using System.Threading.Tasks;

namespace RealEstate_Dapper_UI.ViewComponents.Notification;

public class _NavbarNotificationComponentPartial : ViewComponent
{
    private readonly IApiService _apiService;

    public _NavbarNotificationComponentPartial(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        int unreadCount = 0;
        
        if (UserClaimsPrincipal != null && UserClaimsPrincipal.Identity != null && UserClaimsPrincipal.Identity.IsAuthenticated)
        {
            var data = await _apiService.GetAsync<RealEstate_Dapper_UI.Dtos.NotificationDtos.UnreadNotificationCountDto>("Notifications/unread-count");
            if (data != null)
            {
                unreadCount = data.UnreadCount;
            }
        }
        
        ViewBag.UnreadCount = unreadCount;
        return View();
    }
}
