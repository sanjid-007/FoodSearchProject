using FoodSearchApi.DTOs;
using Nest;
namespace FoodSearchApi.Services.Filters
{
    public class FuzzySearchFilter<T> : IFilter<T>
    {
        public QueryContainer? Apply(SearchQuery req)
        {
            if (string.IsNullOrWhiteSpace(req.Q))
                return null;

            var sanitizedQuery = req.Q.ToLower().Trim();
            var queries = new List<QueryContainer>();
            queries.Add(new MatchQuery
            {
                Field = "name",
                Query = sanitizedQuery,
                Boost = 15.0
            });
            queries.Add(new MatchQuery
            {
                Field = "name",
                Query = sanitizedQuery,
                Boost = 8.0,
                Fuzziness = Fuzziness.Auto,
                PrefixLength = 0
            });
            queries.Add(new MatchPhrasePrefixQuery
            {
                Field = "name",
                Query = sanitizedQuery,
                Boost = 6.0,
                MaxExpansions = 50
            });
            queries.Add(new WildcardQuery
            {
                Field = "name",
                Value = $"*{sanitizedQuery}*",
                Boost = 4.0,
                CaseInsensitive = true
            });

            if (sanitizedQuery.Length >= 3 && sanitizedQuery.Length <= 8)
            {
                var wildcardPattern = "*" + string.Join("*", sanitizedQuery.ToCharArray()) + "*";
                queries.Add(new WildcardQuery
                {
                    Field = "name",
                    Value = wildcardPattern,
                    Boost = 3.0,
                    CaseInsensitive = true
                });
            }

            queries.Add(new MatchQuery
            {
                Field = "description",
                Query = sanitizedQuery,
                Boost = 2.0,
                Fuzziness = Fuzziness.Auto
            });

            return new BoolQuery
            {
                Should = queries,
                MinimumShouldMatch = 1
            };
        }
    }
}