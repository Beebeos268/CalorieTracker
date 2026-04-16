using CalorieTracker.DTOs;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using CalorieTracker.Data;

namespace CalorieTracker.Services
{
    public class FoodEntryService : IFoodEntryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FoodEntryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ApiResponse<IEnumerable<FoodEntry>>> GetAllAsync(PaginationQueryDto queryDto)
        {
            var entries = await _unitOfWork.FoodEntry.GetAllAsync(queryDto);

            var response = new ApiResponse<IEnumerable<FoodEntry>>();
            response.Success = true;
            response.Data = entries;
            response.Message = "Lấy danh sách thành công";
            return response;
        }

        public async Task<ApiResponse<FoodEntry>> GetByIdAsync(int id)
        {
            var entry = await _unitOfWork.FoodEntry.GetByIdAsync(id);
            var response = new ApiResponse<FoodEntry>();

            if (entry == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy";
            }
            else
            {
                response.Success = true;
                response.Data = entry;
                response.Message = "Lấy thành công";
            }
            return response;
        }

        public async Task<ApiResponse<FoodEntry>> UpdateEntry(int id, FoodEntryUpdateDto updateDto)
        {
            var response = new ApiResponse<FoodEntry>();
            var entry = await _unitOfWork.FoodEntry.GetByIdAsync(id);

            if (entry == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy để cập nhật";
                return response;
            }
            entry.TenMonAn = updateDto.Description ?? entry.TenMonAn;
            entry.SoCalo = updateDto.Calories;
            entry.ThoiGianAn = updateDto.EntryDate;

            await _unitOfWork.CompleteAsync();

            response.Success = true;
            response.Data = entry; 
            response.Message = "Cập nhật thành công";
            return response;
        }
        public async Task<ApiResponse<object>> DeleteAsync(int id)
        {
            var response = new ApiResponse<object>();
            var entry = await _unitOfWork.FoodEntry.GetByIdAsync(id); 

            if (entry == null)
            {
                response.Success = false;
                response.Message = "Không tìm thấy để xóa";
                return response;
            }

            await _unitOfWork.FoodEntry.DeleteAsync(entry.Id); 
            await _unitOfWork.CompleteAsync();

            response.Success = true;
            response.Message = "Xóa thành công";
            return response;
        }

        public async Task<ApiResponse<FoodEntry>> AddFoodEntryAsync(CreateFoodEntryDto createDto)
        {
            var foodEntryModel = new FoodEntry
            {
                TenMonAn = createDto.TenMonAn,
                SoCalo = createDto.SoCalo,
                ThoiGianAn = createDto.NgayAn,
            };

            await _unitOfWork.FoodEntry.AddAsync(foodEntryModel);
            await _unitOfWork.CompleteAsync(); 
            var response = new ApiResponse<FoodEntry>();
            response.Success = true;
            response.Data = foodEntryModel; 
            response.Message = "Thêm thành công!";
            return response;
        }

        public async Task<ApiResponse<bool>> UpdateImageUrlAsync(int id, string imageUrl)
        {
            var entry = await _unitOfWork.FoodEntry.GetByIdAsync(id);
            if (entry == null)
            {
                return new ApiResponse<bool> { Success = false, Message = "Không tìm thấy" };
            }

            entry.ImageUrl = imageUrl;
            await _unitOfWork.CompleteAsync();
            return new ApiResponse<bool> { Success = true, Data = true };
        }
    }
}