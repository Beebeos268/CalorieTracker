public class FoodEntryDtoV2
{
    public int Id { get; set; }
    public string FoodName { get; set; } = string.Empty;
    public decimal CaloriesPerServing { get; set; } 
    public int TotalServings { get; set; }  
    public DateTime DateEaten { get; set; }
}