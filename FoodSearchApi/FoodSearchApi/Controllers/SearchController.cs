using FoodSearchApi.DTOs;
using FoodSearchApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FoodSearchApi.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
       private readonly SearchManager _searchManager;
        public SearchController(SearchManager searchManager)
        {
            _searchManager = searchManager;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] SearchQuery query)
        {
            var results = await _searchManager.SearchAsync(query);
            return Ok(results);
        }

    }
}
