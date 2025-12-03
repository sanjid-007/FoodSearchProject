using Microsoft.AspNetCore.Mvc;

namespace FoodSearchApi.DTOs
{
    public class SearchQuery
    {
        [FromQuery(Name = "q")]
        public string? Q { get; set; }

        [FromQuery(Name = "limit")]
        public int? Limit { get; set; } = 20;

        [FromQuery(Name = "offset")]
        public int? Offset { get; set; } = 0;

        [FromQuery(Name = "lat")]
        public double? Lat { get; set; }

        [FromQuery(Name = "lon")]
        public double? Lon { get; set; }

        [FromQuery(Name = "radius")]
        public int? Radius { get; set; }

        [FromQuery(Name = "min_rating")]
        public double? MinRating { get; set; }

        [FromQuery(Name = "max_delivery_fee")]
        public int? MaxDeliveryFee { get; set; }

        [FromQuery(Name = "sort_by")]
        public string? SortBy { get; set; }

        [FromQuery(Name = "order")]
        public string? Order { get; set; }

        [FromQuery(Name = "type")]
        public string? Type { get; set; }

        [FromQuery(Name = "min_price")]
        public int? MinPrice { get; set; }

        [FromQuery(Name = "max_price")]
        public int? MaxPrice { get; set; }

        [FromQuery(Name = "restaurant_id")]
        public string? RestaurantId { get; set; }
    }
}
