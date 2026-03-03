
namespace DecoratorChallenge.Abstractions
{
    public abstract class DataRepositoryDecorator : IDataRepository
    {
        private readonly IDataRepository _innerRepository;

        protected DataRepositoryDecorator(IDataRepository innerRepository)
        {
            _innerRepository = innerRepository;
        }

        public virtual Task<string> GetDataAsync(int id)
        {
            return _innerRepository.GetDataAsync(id);
        }
    }
}
