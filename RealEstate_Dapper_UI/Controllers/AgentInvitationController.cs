using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers;

[AllowAnonymous]
public sealed class AgentInvitationController : Controller
{
    private readonly IApiService _apiService;

    public AgentInvitationController(IApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public IActionResult Accept(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest("Davet bağlantısı geçersiz.");

        return View(new AcceptEmployeeInvitationDto { Token = token });
    }

    [HttpPost]
    public async Task<IActionResult> Accept(AcceptEmployeeInvitationDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var (_, error) = await _apiService.PostAsync<AcceptEmployeeInvitationDto, string>(
            "Employee/accept-invitation",
            dto);
        if (!string.IsNullOrWhiteSpace(error))
        {
            ViewBag.ErrorMessage = error;
            return View(dto);
        }

        TempData["success"] = "Şifreniz güvenli biçimde oluşturuldu. Giriş yapabilirsiniz.";
        return RedirectToAction("Index", "Login");
    }
}
