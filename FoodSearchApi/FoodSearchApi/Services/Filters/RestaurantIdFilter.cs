using FoodSearchApi.DTOs;
using Nest;

namespace FoodSearchApi.Services.Filters
{
    public class RestaurantIdFilter<T> : IFilter<T>
    {
        public QueryContainer? Apply(SearchQuery req)
        {
            if (string.IsNullOrWhiteSpace(req.RestaurantId))
                return null;
            return new TermQuery
            {
                Field = "restaurantId.keyword", 
                Value = req.RestaurantId
            };
        }
    }
}
