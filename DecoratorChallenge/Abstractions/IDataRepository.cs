namespace DecoratorChallenge.Abstractions
{
    public interface IDataRepository
    {
        Task<string> GetDataAsync(int id);
    }
}
