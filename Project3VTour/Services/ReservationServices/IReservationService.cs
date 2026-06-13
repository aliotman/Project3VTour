using Project3VTour.Dtos.ReservationDtos;

namespace Project3VTour.Services.ReservationServices
{
    public interface IReservationService
    {
        Task CreateReservationAsync(CreateReservationDto createReservationDto);
        Task<int> GetTotalPersonCountByTourIdAsync(string tourId);
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
        Task DeleteReservationAsync(string id);
        Task<ResultReservationDto> GetReservationByIdAsync(string id);
    }
}
