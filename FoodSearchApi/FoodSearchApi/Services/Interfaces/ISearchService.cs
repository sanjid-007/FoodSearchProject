using FoodSearchApi.DTOs;
namespace FoodSearchApi.Services.Interfaces
{
    public interface ISearchService<T>
    {
        Task<List<T>> SearchAsync(SearchQuery query);
    }
}
