using Microsoft.AspNetCore.Mvc;
using Project3VTour.Services.ReservationServices;
using Project3VTour.Services.TourServices;

namespace Project3VTour.Controllers
{
    public class AdminReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ITourService _tourService;

        public AdminReservationController(
            IReservationService reservationService,
            ITourService tourService)
        {
            _reservationService = reservationService;
            _tourService        = tourService;
        }


        public async Task<IActionResult> ReservationList()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();


            var tours = await _tourService.GetAllTourAsync();
            var tourDict = tours.ToDictionary(t => t.TourId, t => t.Title?.Tr ?? "—");
            ViewBag.TourNames = tourDict;

            return View(reservations);
        }


        public async Task<IActionResult> DeleteReservation(string id)
        {
            await _reservationService.DeleteReservationAsync(id);
            return RedirectToAction("ReservationList");
        }
    }
}
