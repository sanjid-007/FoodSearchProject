using FoodSearchApi.DTOs;
using FoodSearchApi.Services.Filters;
using Nest;
public class RatingFilter<T> : IFilter<T>
{
    public QueryContainer? Apply(SearchQuery req)
    {
        if (!req.MinRating.HasValue)
            return null;
        return new NumericRangeQuery
        {
            Field = "averageRating",
            GreaterThanOrEqualTo = req.MinRating
        };
    }
}
