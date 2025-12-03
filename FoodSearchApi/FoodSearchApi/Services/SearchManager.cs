using FoodSearchApi.DTOs;
using FoodSearchApi.Models;
using FoodSearchApi.Services.Interfaces;

namespace FoodSearchApi.Services
{
    public class SearchManager
    {
        private readonly ISearchService<MenuItemWithRestaurantInfo> _itemSearch;
        private readonly ISearchService<Restaurant> _restaurantSearch;

        public SearchManager(
            ISearchService<MenuItemWithRestaurantInfo> itemSearch,
            ISearchService<Restaurant> restaurantSearch)
        {
            _itemSearch = itemSearch;
            _restaurantSearch = restaurantSearch;
        }

        public async Task<object> SearchAsync(SearchQuery query)
        {
            if (!string.IsNullOrEmpty(query.RestaurantId))
            {
                var items = await _itemSearch.SearchAsync(query);
                return new { restaurants = new List<Restaurant>(), items };
            }

            if (query.Type == "items")
            {
                var items = await _itemSearch.SearchAsync(query);
                return new { restaurants = new List<Restaurant>(), items };
            }

            if (query.Type == "restaurant")
            {
                var restaurants = await _restaurantSearch.SearchAsync(query);
                return new { restaurants, items = new List<MenuItem>() };
            }

            var restaurantResults = await _restaurantSearch.SearchAsync(query);
            var itemResults = await _itemSearch.SearchAsync(query);

            return new
            {
                restaurants = restaurantResults,
                items = itemResults
            };
        }
    }

}
