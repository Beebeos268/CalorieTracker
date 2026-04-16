using CalorieTracker.Models;
using CalorieTracker.DTOs; 
using System.Collections.Generic; 
using System.Threading.Tasks;  

namespace CalorieTracker.Services
{
    public interface IFoodEntryService
    {
        Task<ApiResponse<FoodEntry>> AddFoodEntryAsync(CreateFoodEntryDto createDto);

        Task<ApiResponse<IEnumerable<FoodEntry>>> GetAllAsync(PaginationQueryDto queryDto);
        Task<ApiResponse<FoodEntry>> GetByIdAsync(int id);
        Task<ApiResponse<FoodEntry>> UpdateEntry(int id, FoodEntryUpdateDto updateDto);
        Task<ApiResponse<object>> DeleteAsync(int id);
        Task<ApiResponse<bool>> UpdateImageUrlAsync(int id, string imageUrl);
    }
}