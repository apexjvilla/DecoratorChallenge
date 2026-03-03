using DecoratorChallenge.Abstractions;

namespace DecoratorChallenge.Implementations
{
    public class CachingDataRepository : DataRepositoryDecorator
    {
        private readonly Dictionary<int, string> _cache = new();

        public CachingDataRepository(IDataRepository innerRepository)
            : base(innerRepository)
        {
        }

        public override async Task<string> GetDataAsync(int id)
        {
            if (_cache.TryGetValue(id, out var cachedData))
            {
                Console.WriteLine($"Cache hit for ID: {id}");
                return cachedData;
            }

            Console.WriteLine($"Cache miss for ID: {id}. Fetching from inner repository.");

            var data = await base.GetDataAsync(id);
            _cache[id] = data;

            return data;
        }
    }
}
