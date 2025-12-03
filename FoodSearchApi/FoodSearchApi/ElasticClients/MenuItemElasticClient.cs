using Nest;

namespace FoodSearchApi.ElasticClients
{
    public class MenuItemElasticClient : ElasticClient
    {
        public MenuItemElasticClient(string url, string index)
            : base(new ConnectionSettings(new Uri(url)).DefaultIndex(index))
        {
        }
    }
}
