using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.BLL.Dtos;

public record RestaurantDto(int Id, string Name, string Address, decimal MinOrderAmount, bool IsOpen);

public record SaveRestaurantDto(
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва ресторану: 2–100 символів")] string Name,
    [Required(ErrorMessage = "Адреса обов'язкова")] string Address,
    [Range(0.0, 1_000_000, ErrorMessage = "Мінімальна сума замовлення не може бути від'ємною")] decimal MinOrderAmount,
    bool IsOpen);
