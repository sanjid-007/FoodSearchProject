using Nest;

namespace FoodSearchApi.Models
{
    public class MenuItemWithRestaurantInfo
    {
        public string Id { get; set; } = string.Empty;
        public string RestaurantId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int MinDeliveryTime { get; set; }
        public int Price { get; set; }
        public int Discount { get; set; }
        public int? CustomRadius { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public double AverageRating { get; set; }
        public int RatingCount { get; set; }
        public int DeliveryFee { get; set; }

        [GeoPoint]
        public GeoLocation? Location { get; set; }
    }
}
