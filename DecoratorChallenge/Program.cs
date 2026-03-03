using DecoratorChallenge.Abstractions;
using DecoratorChallenge.Implementations;
using DecoratorChallenge.UI;
using System.Data;

namespace DecoratorChallenge
{
    internal class Program
    {
        private static async Task Main()
        {
            var slowRepository = new SlowDataRepository();

            var cachingRepository = new CachingDataRepository(slowRepository);

            IDataRepository repo = new LoggingDataRepository(cachingRepository);

            while (true)
            {
                int value = InputReader.ReadInput();

                string data = await repo.GetDataAsync(value);

                Console.WriteLine(data);

                Console.WriteLine(new string('=', 50));
                Console.WriteLine();
            }
        }


    }
}