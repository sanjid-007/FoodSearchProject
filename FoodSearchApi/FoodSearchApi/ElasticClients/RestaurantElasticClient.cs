using Nest;

namespace FoodSearchApi.ElasticClients
{
    public class RestaurantElasticClient : ElasticClient
    {
        public RestaurantElasticClient(string url, string index)
            : base(new ConnectionSettings(new Uri(url)).DefaultIndex(index))
        {
        }
    }
}
