using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RealEstate_Dapper_Api.Dtos.FavoriteDtos;
using RealEstate_Dapper_Api.Repositories.FavoriteRepository;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace RealEstate_Dapper_Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Member")]
public sealed class FavoritesController : ControllerBase
{
    private readonly IFavoriteRepository _favoriteRepository;

    public FavoritesController(IFavoriteRepository favoriteRepository)
    {
        _favoriteRepository = favoriteRepository;
    }

    [HttpPost("Toggle")]
    public async Task<IActionResult> Toggle([FromBody] ToggleFavoriteDto request)
    {
        var appUserId = GetCurrentUserId();
        if (!appUserId.HasValue)
            return Unauthorized();

        var isFavorite = await _favoriteRepository.IsFavoriteAsync(appUserId.Value, request.ProductId);
        if (isFavorite)
        {
            await _favoriteRepository.RemoveFavoriteAsync(appUserId.Value, request.ProductId);
            return Ok(new ToggleFavoriteResponseDto { IsFavorite = false });
        }

        await _favoriteRepository.AddFavoriteAsync(appUserId.Value, request.ProductId);
        return Ok(new ToggleFavoriteResponseDto { IsFavorite = true });
    }

    [HttpGet("MyFavorites")]
    public async Task<IActionResult> MyFavorites()
    {
        var appUserId = GetCurrentUserId();
        if (!appUserId.HasValue)
            return Unauthorized();

        var favorites = await _favoriteRepository.GetFavoritesByUserIdAsync(appUserId.Value);
        return Ok(favorites);
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                    ?? User.FindFirstValue("sub");

        return int.TryParse(value, out var appUserId) ? appUserId : null;
    }
}
