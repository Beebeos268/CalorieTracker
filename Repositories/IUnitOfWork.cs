namespace CalorieTracker.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IFoodEntryRepository FoodEntry { get; }
        Task<int> CompleteAsync();
    }
}