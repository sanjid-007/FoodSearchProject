using Nest;

namespace FoodSearchApi.Models
{
    public class MenuItem
    {
        public string Id { get; set; } = string.Empty;
        public string RestaurantId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int MinDeliveryTime { get; set; }
        public int Price { get; set; }
        public int Discount { get; set; }
        public int? CustomRadius { get; set; }
       
    }
}
