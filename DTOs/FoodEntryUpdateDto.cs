namespace CalorieTracker.DTOs
{
    public class FoodEntryUpdateDto
    {
        public string?   Description { get; set; }
        public int Calories { get; set; }
        public DateTime EntryDate { get; set; }
        public string? ImageUrl { get; set; }

    }
}