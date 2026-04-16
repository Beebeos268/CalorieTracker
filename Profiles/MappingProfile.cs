using AutoMapper;
using CalorieTracker.Models;        
using CalorieTracker.DTOs;           
using CalorieTracker.DTOs.FoodEntry;

namespace CalorieTracker.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDto, AppUser>()
                .ForMember(
                    dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Email)
                );
            CreateMap<FoodEntry, FoodEntryDto>();
            CreateMap<CreateFoodEntryDto, FoodEntry>();
            CreateMap<FoodEntryUpdateDto, FoodEntry>();
            CreateMap<FoodEntry, FoodEntryDtoV2>()
                    .ForMember(dest => dest.CaloriesPerServing,
                               opt => opt.MapFrom(src => src.SoCalo / src.SoLuongKhauPhan))
                    .ForMember(dest => dest.TotalServings,
                               opt => opt.MapFrom(src => src.SoLuongKhauPhan));
        }
    }
}