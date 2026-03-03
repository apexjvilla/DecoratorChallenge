using DecoratorChallenge.Abstractions;

namespace DecoratorChallenge.Implementations
{
    public class SlowDataRepository : IDataRepository
    {
        public async Task<string> GetDataAsync(int id)
        {
            await Task.Delay(1000); // Simulate network latency 

            return $"Data for {id}";
        }
    }
}
