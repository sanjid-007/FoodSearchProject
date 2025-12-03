using FoodSearchApi.DTOs;
using FoodSearchApi.ElasticClients;
using FoodSearchApi.Models;
using FoodSearchApi.Services.Filters;
using FoodSearchApi.Services.Interfaces;
using Nest;

public class RestaurantSearchService : ISearchService<Restaurant>
{
    private readonly RestaurantElasticClient _client;
    private readonly IEnumerable<IFilter<Restaurant>> _filters;
    public RestaurantSearchService(RestaurantElasticClient client, IEnumerable<IFilter<Restaurant>> filters)
    {
        _client = client;
        _filters = filters;
    }

    public async Task<List<Restaurant>> SearchAsync(SearchQuery query)
    {
        var queries = _filters
    .Select(f => f.Apply(query))
    .OfType<QueryContainer>()    
    .ToList();

        var mustQueries = queries
        .Select(qc => new Func<QueryContainerDescriptor<Restaurant>, QueryContainer>(_ => qc))
        .ToList();

        var response = await _client.SearchAsync<Restaurant>(s => s
            .Index("restaurants")
            .Query(q => q
                .Bool(b => b
                    .Must(mustQueries)  
                )
            )
            .Sort(so =>
            {
                if (!string.IsNullOrEmpty(query.SortBy))
                {
                    switch (query.SortBy.ToLower())
                    {
                        case "averagerating":
                            so = query.Order?.ToLower() == "desc"
                                ? so.Descending(f => f.AverageRating)
                                : so.Ascending(f => f.AverageRating);
                            break;
                        case "rating":
                            so = query.Order?.ToLower() == "desc"
                                ? so.Descending(f => f.RatingCount)
                                : so.Ascending(f => f.RatingCount);
                            break;
                        case "deliveryfee":
                            so = query.Order?.ToLower() == "desc"
                                ? so.Descending(f => f.DeliveryFee)
                                : so.Ascending(f => f.DeliveryFee);
                            break;
                    }
                }
                return so;
            })
            .From(query.Offset ?? 0)
            .Size(query.Limit ?? 20)
        );

        if (!response.IsValid)
        {

            throw new Exception(response.ServerError?.ToString() ?? "Elasticsearch search failed");
        }

        return response.Documents.ToList();
    }
}
