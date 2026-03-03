using DecoratorChallenge.Abstractions;

namespace DecoratorChallenge.Implementations
{
    public class LoggingDataRepository : DataRepositoryDecorator
    {
        public LoggingDataRepository(IDataRepository innerRepository) 
            : base(innerRepository)
        {
        }

        public override async Task<string> GetDataAsync(int id)
        {
            Console.WriteLine($"[LOG] Fetching data for ID: {id} at {DateTime.Now}");

            var data = await base.GetDataAsync(id);

            Console.WriteLine($"[LOG] Finished fetching data for ID: {id} at {DateTime.Now}");

            return data;
        }
    }
}
