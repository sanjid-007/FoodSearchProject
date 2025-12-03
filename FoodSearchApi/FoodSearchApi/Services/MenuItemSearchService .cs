using FoodSearchApi.DTOs;
using FoodSearchApi.ElasticClients;
using FoodSearchApi.Models;
using FoodSearchApi.Services.Filters;
using FoodSearchApi.Services.Interfaces;
using Nest;
public class MenuItemSearchService : ISearchService<MenuItemWithRestaurantInfo>
{
    private readonly MenuItemElasticClient _client;
    private readonly IEnumerable<IFilter<MenuItemWithRestaurantInfo>> _filters;
    public MenuItemSearchService(MenuItemElasticClient client, IEnumerable<IFilter<MenuItemWithRestaurantInfo>> filters)
    {
        _client = client;
        _filters = filters;
    }

    public async Task<List<MenuItemWithRestaurantInfo>> SearchAsync(SearchQuery query)
    {
        var queries = _filters
               .Select(f => f.Apply(query))
               .OfType<QueryContainer>()
               .ToList();
        var mustQueries = queries
        .Select(qc => new Func<QueryContainerDescriptor<MenuItemWithRestaurantInfo>, QueryContainer>(_ => qc))
        .ToList();

        var response = await _client.SearchAsync<MenuItemWithRestaurantInfo>(s => s
            .Index("menuitems")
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
                        case "price":
                            so = query.Order?.ToLower() == "desc"
                                ? so.Descending(f => f.Price)
                                : so.Ascending(f => f.Price);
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
                        case "location":
                            if (query.Lat.HasValue && query.Lon.HasValue)
                            {
                                so = so.GeoDistance(g => g
                                    .Field(f => f.Location)
                                    .Points(new GeoLocation(query.Lat.Value, query.Lon.Value))
                                    .Order(query.Order?.ToLower() == "desc" ? SortOrder.Descending : SortOrder.Ascending)
                                );
                            }
                            break;

                        case "relevance":
                        default:
                            so = query.Order?.ToLower() == "desc"
                                ? so.Descending(SortSpecialField.Score)
                                : so.Ascending(SortSpecialField.Score);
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
