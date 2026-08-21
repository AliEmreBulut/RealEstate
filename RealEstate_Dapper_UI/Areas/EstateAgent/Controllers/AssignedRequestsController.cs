using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.PropertyRequestDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Areas.EstateAgent.Controllers;

[Area("EstateAgent")]
[Authorize(Roles = "Agent")]
public sealed class AssignedRequestsController : Controller
{
    private readonly IApiService _apiService;
    public AssignedRequestsController(IApiService apiService) => _apiService = apiService;

    public async Task<IActionResult> Index()
    {
        var values = await _apiService.GetAsync<List<ResultPropertyRequestDto>>("PropertyRequests/assigned-to-me");
        return View(values ?? new());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProgress(int id, UpdatePropertyRequestProgressDto dto)
    {
        var ok = await _apiService.PostAsync($"PropertyRequests/{id}/progress", dto);
        TempData[ok ? "success" : "error"] = ok ? "Müşteri süreci güncellendi." : "Güncelleme yapılamadı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitForApproval(int id)
    {
        var ok = await _apiService.PostAsync($"PropertyRequests/{id}/submit-for-approval", new { });
        TempData[ok ? "success" : "error"] = ok
            ? "İlan talebi yönetici onayına gönderildi."
            : "Onaya gönderme işlemi tamamlanamadı.";
        return RedirectToAction(nameof(Index));
    }
}
