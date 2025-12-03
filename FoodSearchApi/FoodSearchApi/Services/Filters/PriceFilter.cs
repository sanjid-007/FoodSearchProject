using FoodSearchApi.DTOs;
using FoodSearchApi.Services.Filters;
using Nest;
public class PriceFilter<T> : IFilter<T>
{
    public QueryContainer? Apply(SearchQuery req)
    {
        if (!req.MinPrice.HasValue && !req.MaxPrice.HasValue)
            return null;

        return new NumericRangeQuery
        {
            Field = "price",
            GreaterThanOrEqualTo = req.MinPrice,
            LessThanOrEqualTo = req.MaxPrice
        };
    }
}
