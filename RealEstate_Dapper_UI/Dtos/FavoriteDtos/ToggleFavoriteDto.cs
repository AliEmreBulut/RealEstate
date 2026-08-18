using System.ComponentModel.DataAnnotations;

namespace RealEstate_Dapper_UI.Dtos.FavoriteDtos;

public sealed class ToggleFavoriteDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }
}
