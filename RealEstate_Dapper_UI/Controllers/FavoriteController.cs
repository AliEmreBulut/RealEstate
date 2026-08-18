using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_UI.Dtos.FavoriteDtos;
using RealEstate_Dapper_UI.Dtos.ProductDtos;
using RealEstate_Dapper_UI.Services;
using System.Security.Claims;

namespace RealEstate_Dapper_UI.Controllers;

[Route("Favorite")]
public sealed class FavoriteController : Controller
{
    private readonly IApiService _apiService;

    public FavoriteController(IApiService apiService)
    {
        _apiService = apiService;
    }

    [Authorize(Roles = "Member")]
    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index()
    {
        var favorites = await GetFavoritesAsync();
        return View(favorites);
    }

    [HttpGet("Ids")]
    public async Task<IActionResult> Ids()
    {
        if (!TryGetCurrentUserId(out _))
            return Ok(new { productIds = Array.Empty<int>(), requireLogin = true });
        if (!User.IsInRole("Member"))
            return Forbid();

        var favorites = await GetFavoritesAsync();
        return Ok(new { productIds = favorites.Select(x => x.ProductID) });
    }

    [HttpPost("Toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle([FromBody] ToggleFavoriteDto request)
    {
        if (!TryGetCurrentUserId(out _))
            return StatusCode(StatusCodes.Status401Unauthorized, new { requireLogin = true });
        if (!User.IsInRole("Member"))
            return Forbid();

        if (!ModelState.IsValid)
            return BadRequest(new { message = "Geçerli bir ilan seçilmelidir." });

        var result = await _apiService.PostAsync<ToggleFavoriteDto, ToggleFavoriteResponseDto>(
            "Favorites/Toggle",
            request
        );

        if (result.Data is null)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new { message = result.ErrorMessage ?? "Favori işlemi tamamlanamadı." }
            );
        }

        return Ok(result.Data);
    }

    private async Task<List<ResultProductListWithCategoryDto>> GetFavoritesAsync()
    {
        var favorites = await _apiService.GetAsync<List<ResultProductListWithCategoryDto>>(
            "Favorites/MyFavorites"
        );

        return favorites ?? new List<ResultProductListWithCategoryDto>();
    }

    private bool TryGetCurrentUserId(out int appUserId)
    {
        appUserId = 0;
        if (User.Identity?.IsAuthenticated != true)
            return false;

        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("sub");

        return int.TryParse(value, out appUserId);
    }
}
