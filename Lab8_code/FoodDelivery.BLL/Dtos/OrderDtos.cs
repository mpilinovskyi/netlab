using System.ComponentModel.DataAnnotations;
using FoodDelivery.BLL.Common;
using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Dtos;

public record OrderListItemDto(
    int Id, string CustomerName, string? RestaurantName, DateTime CreatedAt,
    OrderStatus Status, decimal TotalAmount);

public record OrderItemDto(
    int Id, int DishId, string DishName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record OrderDetailsDto(
    int Id, int CustomerId, string CustomerName, string? RestaurantName, string DeliveryAddress,
    DateTime CreatedAt, OrderStatus Status, List<OrderItemDto> Items, decimal TotalAmount);

public class OrderQuery : PageQuery
{
    public OrderStatus? Status { get; set; }
    public int? RestaurantId { get; set; }
    public bool Desc { get; set; } = true; // спочатку нові
}

// DeliveryAddress необов'язковий: null → адреса з профілю клієнта
public record CreateOrderDto(
    [Range(1, int.MaxValue, ErrorMessage = "Некоректний id клієнта")] int? CustomerId, // обов'язковий лише для Staff і Admin
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Адреса доставки: 5–200 символів")] string? DeliveryAddress);

public record AddOrderItemDto(
    [Range(1, int.MaxValue, ErrorMessage = "Некоректний id страви")] int DishId,
    [Range(1, 20, ErrorMessage = "Кількість: 1–20")] int Quantity);

public record UpdateOrderItemDto(
    [Range(1, 20, ErrorMessage = "Кількість: 1–20")] int Quantity);
