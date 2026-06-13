using Project3VTour.Dtos.TourImageDtos;

namespace Project3VTour.Services.TourImageServices
{
    public interface ITourImageService
    {
        Task<List<ResultTourImageDto>> GetAllImagesAsync();
        Task<ResultTourImageDto> GetImagesByTourIdAsync(string tourId);
        Task CreateTourImageAsync(CreateTourImageDto createTourImageDto);
        Task DeleteTourImageAsync(string id);
    }
}