using FoodSearchApi.DTOs;
using FoodSearchApi.Services.Filters;
using Nest;

public class DeliveryFeeFilter<T> : IFilter<T>
{
    public QueryContainer? Apply(SearchQuery req)
    {
        if (!req.MaxDeliveryFee.HasValue)
            return null;

        return new NumericRangeQuery
        {
            Field = "deliveryFee",
            LessThanOrEqualTo = req.MaxDeliveryFee
        };
    }
}