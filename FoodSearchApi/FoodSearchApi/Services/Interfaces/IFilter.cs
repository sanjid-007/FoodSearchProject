
using FoodSearchApi.DTOs;
using Nest;

namespace FoodSearchApi.Services.Filters
{
    public interface IFilter<T>
    {
        QueryContainer? Apply(SearchQuery query);
    }
}
