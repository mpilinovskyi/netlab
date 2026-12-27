using System.ComponentModel.DataAnnotations;

namespace FoodDelivery.Api.Dtos;

public record RegisterDto(
    [EmailAddress, StringLength(100)] string Email,
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Пароль має містити щонайменше 8 символів")] string Password,
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ім'я: 2–100 символів")] string FullName,
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Телефон у форматі +380XXXXXXXXX")] string Phone,
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Адреса: 5–200 символів")] string DefaultAddress);

public record LoginDto(
    [EmailAddress] string Email,
    string Password);

public record TokenDto(string AccessToken, DateTime ExpiresAt);

// CustomerId і FullName — null для оператора й адміністратора: профілю клієнта в них немає
public record MeDto(int UserId, string Email, string Role, int? CustomerId, string? FullName);
