using CalorieTracker.Data; 

namespace CalorieTracker.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CalorieTrackerDbContext _context;

        public IFoodEntryRepository FoodEntry { get; private set; }
       
        public UnitOfWork(CalorieTrackerDbContext context)
        {
            _context = context;

            FoodEntry = new FoodEntryRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}