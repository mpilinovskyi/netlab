using FoodDelivery.DAL.Entities;

namespace FoodDelivery.BLL.Dtos;

public static class MappingExtensions
{
    public static RestaurantDto ToDto(this Restaurant restaurant) =>
        new(restaurant.Id, restaurant.Name, restaurant.Address, restaurant.MinOrderAmount, restaurant.IsOpen);

    public static DishDto ToDto(this Dish dish) =>
        new(dish.Id, dish.RestaurantId, dish.Name, dish.Description, dish.Price, dish.WeightGrams, dish.IsAvailable);
}
