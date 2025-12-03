using Nest;

namespace FoodSearchApi.Models
{
    public class Restaurant
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public double Lat { get; set; }
        public double Lon { get; set; }
        public List<string> Cuisines { get; set; } = new List<string>();
        public double AverageRating { get; set; } = 0;
        public int RatingCount { get; set; } = 0;
        public int DeliveryFee { get; set; }
        public List<string> PrimaryTags { get; set; } = new List<string>();
        [GeoPoint]
        public GeoLocation Location => new GeoLocation(Lat, Lon);
    }
}
