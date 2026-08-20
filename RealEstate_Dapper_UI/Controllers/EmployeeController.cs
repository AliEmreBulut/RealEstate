using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;
using Newtonsoft.Json;
using RealEstate_Dapper_UI.Dtos.EmployeeDtos;
using System.Text;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    { 
        private readonly IApiService _apiService;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(IApiService apiService, ILogger<EmployeeController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var values = await _apiService.GetAsync<List<ResultEmployeeDto>>("Employee/admin");
                return View(values ?? new List<ResultEmployeeDto>());
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Personel listesi alinamadi; sayfa bos liste ile aciliyor.");
            }
            return View(new List<ResultEmployeeDto>());
        }
        [HttpGet]
        public IActionResult CreateEmployee()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeDto createEmployeeDto)
        {
            if (!ModelState.IsValid) return View(createEmployeeDto);
            var (invitation, error) = await _apiService.PostAsync<CreateEmployeeDto, EmployeeInvitationResultDto>(
                "Employee",
                createEmployeeDto);
            if (invitation != null)
            {
                StoreInvitation(invitation);
                TempData["success"] = "Personel oluşturuldu. Davet bağlantısını güvenli bir kanaldan paylaşın.";
                return RedirectToAction("Index");
            }
            TempData["error"] = error ?? "Personel eklenirken bir hata oluştu.";
            return View(createEmployeeDto);
        }
        [HttpPost]
        public async Task<IActionResult> RenewInvitation(int id)
        {
            var (invitation, error) = await _apiService.PostAsync<object, EmployeeInvitationResultDto>(
                $"Employee/{id}/invitation",
                new { });
            if (invitation != null)
            {
                StoreInvitation(invitation);
                TempData["success"] = "Davet bağlantısı yenilendi; önceki bağlantı artık geçersiz.";
            }
            else
            {
                TempData["error"] = error ?? "Davet bağlantısı yenilenemedi.";
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> DeactivateEmployee(int id, DeactivateEmployeeDto request)
        {
            try
            {
                var (result, error) = await _apiService.PostAsync<DeactivateEmployeeDto, EmployeeLifecycleResultDto>(
                    $"Employee/{id}/deactivate",
                    request);
                if (result != null)
                {
                    TempData["success"] = result.TransferredProductCount > 0
                        ? $"Personel pasifleştirildi ve {result.TransferredProductCount} ilan devredildi."
                        : "Personel başarıyla pasifleştirildi.";
                }
                else
                {
                    TempData["error"] = error ?? "Personel pasifleştirilemedi.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Personel pasiflestirilemedi. EmployeeId: {EmployeeId}", id);
                TempData["error"] = "Pasifleştirme sırasında hata oluştu: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ReactivateEmployee(int id, string? reason)
        {
            var request = new DeactivateEmployeeDto { Reason = reason };
            var (result, error) = await _apiService.PostAsync<DeactivateEmployeeDto, EmployeeLifecycleResultDto>(
                $"Employee/{id}/reactivate",
                request);
            TempData[result != null ? "success" : "error"] = result != null
                ? "Personel yeniden aktifleştirildi. Eski ilanlar otomatik olarak geri atanmadı."
                : error ?? "Personel aktifleştirilemedi.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateEmployee(int id)
        {
            var values = await _apiService.GetAsync<UpdateEmployeeDto>($"Employee/{id}");
            if (values != null)
            {
                return View(values);
            }
            TempData["error"] = "Personel detayları alınamadı.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(UpdateEmployeeDto updateEmployeeDto)
        {
            if (!ModelState.IsValid) return View(updateEmployeeDto);
            var isSuccess = await _apiService.PutAsync("Employee", updateEmployeeDto);
            if (isSuccess)
            {
                TempData["success"] = "Personel başarıyla güncellendi.";
                return RedirectToAction("Index");
            }
            TempData["error"] = "Personel güncellenirken bir hata oluştu.";
            return View(updateEmployeeDto);
        }

        private void StoreInvitation(EmployeeInvitationResultDto invitation)
        {
            TempData["invitationUrl"] = Url.Action(
                "Accept",
                "AgentInvitation",
                new { token = invitation.Token },
                Request.Scheme);
            TempData["invitationExpiresAt"] = invitation.ExpiresAtUtc.ToString("u");
        }
    }
}







