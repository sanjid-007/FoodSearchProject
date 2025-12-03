using FoodSearchApi.DTOs;
using FoodSearchApi.Services.Filters;
using Nest;

public class LocationFilter<T> : IFilter<T>
{
    public QueryContainer? Apply(SearchQuery req)
    {
        if (!req.Lat.HasValue || !req.Lon.HasValue)
            return null;

        return new GeoDistanceQuery
        {
            Field = "location",
            Distance = $"{req.Radius}m",
            Location = new GeoLocation(req.Lat.Value, req.Lon.Value)
        };
    }
}
