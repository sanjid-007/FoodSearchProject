using FoodSearchApi.Data;
using FoodSearchApi.ElasticClients;
using FoodSearchApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nest;

namespace FoodSearchApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FetchDataController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly MenuItemElasticClient _menuItemClient;
        private readonly RestaurantElasticClient _restaurantClient;
        public FetchDataController(MenuItemElasticClient menuItemClient,
        RestaurantElasticClient restaurantClient,
        AppDbContext context)
        {
            _menuItemClient = menuItemClient;
            _restaurantClient = restaurantClient;
            _context = context;
        }

        [HttpPost("index-menuitems")]
        public async Task<IActionResult> IndexMenuItems()
        {
            var indexName = "menuitems";
            var exists = await _menuItemClient.Indices.ExistsAsync(indexName);
            if (exists.Exists)
            {
                await _menuItemClient.Indices.DeleteAsync(indexName);
            }
            await _menuItemClient.Indices.CreateAsync(indexName, c => c
        .Map<MenuItemWithRestaurantInfo>(m => m
            .AutoMap()
            .Properties(ps => ps
                .GeoPoint(g => g
                    .Name(n => n.Location)   
                )
            )
        )
    );

            var menuItems = await _context.MenuItems.ToListAsync();
            var restaurants = await _context.Restaurants.ToListAsync();
            var menuItemsToIndex = menuItems.Select(mi =>
            {
                var restaurant = restaurants.FirstOrDefault(r => r.Id == mi.RestaurantId);
                return new MenuItemWithRestaurantInfo
                {
                    Id = mi.Id,
                    RestaurantId = mi.RestaurantId,
                    Name = mi.Name,
                    Description = mi.Description,
                    MinDeliveryTime = mi.MinDeliveryTime,
                    Price = mi.Price,
                    Discount = mi.Discount,
                    CustomRadius = mi.CustomRadius,
                    Lat = restaurant?.Lat ?? 0,
                    Lon = restaurant?.Lon ?? 0,
                    AverageRating = restaurant?.AverageRating ?? 0,
                    RatingCount = restaurant?.RatingCount ?? 0,
                    DeliveryFee = restaurant?.DeliveryFee ?? 0,
                    Location = restaurant != null ? new GeoLocation(restaurant.Lat, restaurant.Lon) : null
                };
            }).ToList();

            var bulkResponse = await _menuItemClient.BulkAsync(b => b
                    .Index(indexName)
                    .IndexMany(menuItemsToIndex)
            );

            if (bulkResponse.Errors)
                return BadRequest(bulkResponse.ItemsWithErrors);

            return Ok(new
            {
                Count = menuItems.Count,
                Message = "Elasticsearch index was cleared and MenuItems were reindexed successfully"
            });
        }

        [HttpPost("index-restaurants")]
        public async Task<IActionResult> IndexRestaurants()
        {
            var indexName = "restaurants";
            var exists = await _restaurantClient.Indices.ExistsAsync(indexName);
            if (exists.Exists)
            {
                await _restaurantClient.Indices.DeleteAsync(indexName);
            }
            await _restaurantClient.Indices.CreateAsync(indexName, c => c
                .Map<Restaurant>(m => m.AutoMap())
            );
            var restaurants = await _context.Restaurants.ToListAsync();
            var bulkResponse = await _restaurantClient.BulkAsync(b => b
                .Index(indexName)
                .IndexMany(restaurants)
            );

            if (bulkResponse.Errors)
                return BadRequest(bulkResponse.ItemsWithErrors);

            return Ok(new
            {
                Count = restaurants.Count,
                Message = "Restaurants index was cleared and reindexed successfully"
            });
        }

       



    }
}
