namespace CalorieTracker.DTOs.FoodEntry
{
    public class FoodEntryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Calories { get; set; }
        public DateTime DateEaten { get; set; }
    }
}