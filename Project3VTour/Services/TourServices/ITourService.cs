using Microsoft.AspNetCore.Mvc;
using Project3VTour.Dtos.TourDtos;

namespace Project3VTour.Services.TourServices
{
    public interface ITourService
    {
        Task<List<ResultTourDto>> GetAllTourAsync();
        Task CreateTourAsync(CreateTourDto createTourDto);
        Task UpdateTourAsync(UpdateTourDto updateTourDto);
        Task DeleteTourAsync(string id);
        Task<GetTourByIdDto> GetTourByIdAsync(string id);
        Task<PagedTourDto> GetPagedToursAsync(int page, int pageSize, string tourBadge = "all");
        Task<GetTourByIdDto> GetTourDetailByIdAsync(string id);
    }
}
