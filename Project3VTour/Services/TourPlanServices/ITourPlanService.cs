using Project3VTour.Dtos.TourPlanDtos;

namespace Project3VTour.Services.TourPlanServices
{
    public interface ITourPlanService
    {
        Task<List<GetTourPlanDto>> GetTourPlanByTourIdAsync(string tourId);
        Task CreateTourPlanAsync(CreateTourPlanDto createTourPlanDto);
        Task UpdateTourPlanAsync(UpdateTourPlanDto updateTourPlanDto);
        Task DeleteTourPlanAsync(string id);
        Task<GetTourPlanDto> GetTourPlanByIdAsync(string id);
    }
}
