using System.ComponentModel.DataAnnotations;
using FoodDelivery.BLL.Common;

namespace FoodDelivery.BLL.Dtos;

public record DishDto(int Id, int RestaurantId, string Name, string? Description, decimal Price, int WeightGrams, bool IsAvailable);

public record SaveDishDto(
    [Range(1, int.MaxValue, ErrorMessage = "Некоректний id ресторану")] int RestaurantId,
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва страви: 2–100 символів")] string Name,
    [StringLength(500, ErrorMessage = "Опис: до 500 символів")] string? Description,
    [Range(0.01, 1_000_000, ErrorMessage = "Ціна має бути більшою за 0")] decimal Price,
    [Range(1, 5000, ErrorMessage = "Вага: 1–5000 г")] int WeightGrams,
    bool IsAvailable);

public record DishListItemDto(
    int Id, string Name, string RestaurantName, decimal Price, int WeightGrams, bool IsAvailable);

public record DishDetailsDto(
    int Id, int RestaurantId, string RestaurantName, string Name, string? Description,
    decimal Price, int WeightGrams, bool IsAvailable);

public class DishQuery : PageQuery
{
    public int? RestaurantId { get; set; }

    [StringLength(100)]
    public string? Search { get; set; }

    public bool OnlyAvailable { get; set; }

    [RegularExpression("^(name|price)$", ErrorMessage = "sortBy: name або price")]
    public string? SortBy { get; set; }

    public bool Desc { get; set; }
}
