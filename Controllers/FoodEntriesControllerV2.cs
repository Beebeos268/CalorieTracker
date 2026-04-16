using Asp.Versioning;
using AutoMapper;
using CalorieTracker.DTOs;
using CalorieTracker.DTOs.FoodEntry;
using CalorieTracker.Models;
using CalorieTracker.Repositories;
using CalorieTracker.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CalorieTracker.Controller
{
    [ApiVersion("2.0")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]


    public class FoodEntriesControllerV2 : ControllerBase
    {
        private readonly IFoodEntryService _foodEntryService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FoodEntriesControllerV2> _logger;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public FoodEntriesControllerV2(IFoodEntryService foodEntryService, IWebHostEnvironment 
            environment, ILogger<FoodEntriesControllerV2> logger,IMapper mapper, IUnitOfWork unitOfWork)

        {
            _foodEntryService = foodEntryService;
            _environment = environment;
            _logger = logger;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> AddFoodEntry([FromBody] CreateFoodEntryDto createDto)
        {
            _logger.LogInformation("--- Bắt đầu thêm món ăn mới: {FoodName} ---", createDto.TenMonAn);
            try
            {
                var response = await _foodEntryService.AddFoodEntryAsync(createDto);

                if (!response.Success)
                {
                    _logger.LogWarning("Thêm món ăn thất bại. Message: {Message}", response.Message);
                }

                _logger.LogInformation("Thêm món ăn thành công, Id mới là: {Id}", response.Data!.Id);
                return Ok(response!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "--- LỖI 500 KHÔNG MONG MUỐN TẠI AddFoodEntry ---");
                return StatusCode(500, new ApiResponse<object> { Success = false, Message = "Ra dại! Có lỗi server xảy ra." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEntries([FromQuery] PaginationQueryDto queryDto)
        {
            {
                var entries = await _foodEntryService.GetAllAsync(queryDto);
                return Ok(entries);
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var serviceResponse = await _foodEntryService.GetByIdAsync(id);
            if (!serviceResponse.Success)
            {
                return NotFound(serviceResponse);
            }
            var foodEntryEntity = serviceResponse.Data;
            var foodEntryDtoV2 = _mapper.Map<FoodEntryDtoV2>(foodEntryEntity);
            var responseV2 = new ApiResponse<FoodEntryDtoV2> { Success = true, Data = foodEntryDtoV2 };
            return Ok(responseV2);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateEntry(int id, [FromBody] FoodEntryUpdateDto updateDto)
        {
            var response = await _foodEntryService.UpdateEntry(id, updateDto);

            if (!response.Success)
            {
                return NotFound(response); 
            }

            return Ok(response); 
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEntry(int id)
        {
            var response = await _foodEntryService.DeleteAsync(id);

            if (!response.Success)
            {
                return NotFound(response); 
            }

            return Ok(response); 
        }

        [HttpPost("{id}/upload-image")]
        public async Task<IActionResult> UploadFoodImage(int id, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ApiResponse<object> { Success = false, Message = "Chưa chọn file" });
            }
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new ApiResponse<object> { Success = false, Message = "File này không phải ảnh!" });
            }
            var entryResponse = await _foodEntryService.GetByIdAsync(id);
            if (!entryResponse.Success || entryResponse.Data == null)
            {
                return NotFound(new ApiResponse<object> { Success = false, Message = "Không tìm thấy món ăn này" });
            }
            var entry = entryResponse.Data;
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var uploadPath = Path.Combine(_environment.WebRootPath, "uploads");
            var filePath = Path.Combine(uploadPath, uniqueFileName);
            Directory.CreateDirectory(uploadPath);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            entry.ImageUrl = $"/uploads/{uniqueFileName}";
            var updateDto = new FoodEntryUpdateDto
            {
                Description = entry.TenMonAn,
                Calories = entry.SoCalo,
                EntryDate = entry.ThoiGianAn
            };
            updateDto.ImageUrl = entry.ImageUrl;

            var updateResponse = await _foodEntryService.UpdateEntry(id, updateDto);

            return Ok(updateResponse);
        }       
    }

}