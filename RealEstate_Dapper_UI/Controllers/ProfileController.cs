using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Services;

namespace RealEstate_Dapper_UI.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IApiService _apiService;

        public ProfileController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Agent") || User.HasClaim("RoleType", "3"))
            {
                return RedirectToAction("Index", "Dashboard", new { area = "EstateAgent" });
            }

            var userId = User.Claims.FirstOrDefault(x => x.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Login");
            }

            var userDetails = await _apiService.GetAsync<RealEstate_Dapper_UI.Dtos.AppUserDtos.GetAppUserByUserIdDto>($"AppUsers/{userId}");
            if (userDetails != null)
            {
                ViewBag.UserFullName = userDetails.NameSurname ?? "";
                ViewBag.UserName = !string.IsNullOrEmpty(userDetails.NameSurname) ? userDetails.NameSurname : userDetails.Username;
                ViewBag.UserEmail = userDetails.Email ?? "";
                ViewBag.UserPhone = userDetails.PhoneNumber ?? "";
                ViewBag.UserImage = userDetails.ImageUrl ?? "images/default-profile.jpg";
            }

            var favorites = new System.Collections.Generic.List<RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductListWithCategoryDto>();
            if (User.IsInRole("Member"))
            {
                favorites = await _apiService.GetAsync<System.Collections.Generic.List<RealEstate_Dapper_UI.Dtos.ProductDtos.ResultProductListWithCategoryDto>>("Favorites/MyFavorites")
                    ?? favorites;
            }
            ViewBag.Favorites = favorites;

            var requests = await _apiService.GetAsync<System.Collections.Generic.List<RealEstate_Dapper_UI.Dtos.PropertyRequestDtos.ResultPropertyRequestDto>>($"PropertyRequests/GetPropertyRequestByUserId/{userId}");
            ViewBag.PropertyRequests = requests ?? new System.Collections.Generic.List<RealEstate_Dapper_UI.Dtos.PropertyRequestDtos.ResultPropertyRequestDto>();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(RealEstate_Dapper_UI.Dtos.AppUserDtos.UpdateAppUserDto updateAppUserDto)
        {
            var userIdStr = User.Claims.FirstOrDefault(x => x.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out int userId))
            {
                return RedirectToAction("Index", "Login");
            }

            updateAppUserDto.UserId = userId;

            var currentUser = await _apiService.GetAsync<RealEstate_Dapper_UI.Dtos.AppUserDtos.GetAppUserByUserIdDto>($"AppUsers/{userId}");
            if (currentUser != null)
            {
                if (string.IsNullOrEmpty(updateAppUserDto.NameSurname)) updateAppUserDto.NameSurname = currentUser.NameSurname;
                if (string.IsNullOrEmpty(updateAppUserDto.Email)) updateAppUserDto.Email = currentUser.Email;
                if (string.IsNullOrEmpty(updateAppUserDto.PhoneNumber)) updateAppUserDto.PhoneNumber = currentUser.PhoneNumber;
            }

            bool isPasswordChange = !string.IsNullOrEmpty(updateAppUserDto.NewPassword);

            if (isPasswordChange)
            {
                if (string.IsNullOrEmpty(updateAppUserDto.CurrentPassword))
                {
                    TempData["ErrorMessage"] = "Mevcut şifrenizi girmeniz gerekmektedir.";
                    return RedirectToAction("Index");
                }

                if (string.IsNullOrEmpty(updateAppUserDto.ConfirmNewPassword) || updateAppUserDto.NewPassword != updateAppUserDto.ConfirmNewPassword)
                {
                    TempData["ErrorMessage"] = "Yeni şifreler birbiriyle eşleşmiyor.";
                    return RedirectToAction("Index");
                }
            }

            var apiDto = new
            {
                UserId = updateAppUserDto.UserId,
                NameSurname = updateAppUserDto.NameSurname,
                Email = updateAppUserDto.Email,
                PhoneNumber = updateAppUserDto.PhoneNumber,
                CurrentPassword = isPasswordChange ? updateAppUserDto.CurrentPassword : null,
                Password = isPasswordChange ? updateAppUserDto.NewPassword : null
            };

            var (result, errorMessage) = await _apiService.PutAsync<object, string>("AppUsers", apiDto);
            if (string.IsNullOrEmpty(errorMessage))
            {
                TempData["SuccessMessage"] = isPasswordChange ? "Şifreniz başarıyla güncellendi." : "Kişisel bilgileriniz başarıyla güncellendi.";
            }
            else
            {
                TempData["ErrorMessage"] = errorMessage;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelPropertyRequest(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Geçersiz ilan talebi.";
                return Redirect("/Profile/Index#v-pills-requests");
            }

            try
            {
                var (message, error) = await _apiService.PostAsync<object, string>(
                    $"PropertyRequests/{id}/cancel",
                    new { });

                if (string.IsNullOrWhiteSpace(error))
                    TempData["SuccessMessage"] = message ?? "Talebiniz iptal edildi.";
                else
                    TempData["ErrorMessage"] = error;
            }
            catch (HttpRequestException)
            {
                TempData["ErrorMessage"] = "Talep iptal edilirken bağlantı hatası oluştu.";
            }
            catch (TaskCanceledException)
            {
                TempData["ErrorMessage"] = "Talep iptal işlemi zaman aşımına uğradı.";
            }

            return Redirect("/Profile/Index#v-pills-requests");
        }
    }
}
