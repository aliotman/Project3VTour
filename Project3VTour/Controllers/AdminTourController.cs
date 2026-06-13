using Microsoft.AspNetCore.Mvc;
using Project3VTour.Dtos.TourDtos;
using Project3VTour.Dtos.TourImageDtos;
using Project3VTour.Dtos.TourPlanDtos;
using Project3VTour.Services.ReservationServices;
using Project3VTour.Services.ReviewServices;
using Project3VTour.Services.TourImageServices;
using Project3VTour.Services.TourPlanServices;
using Project3VTour.Services.TourServices;

namespace Project3VTour.Controllers
{
    public class AdminTourController : Controller
    {
        private readonly ITourService _tourService;
        private readonly IReservationService _reservationService;
        private readonly IReviewService _reviewService;
        private readonly ITourPlanService _tourPlanService;
        private readonly ITourImageService _tourImageService;

        public AdminTourController(
            ITourService tourService,
            IReservationService reservationService,
            IReviewService reviewService,
            ITourPlanService tourPlanService,
            ITourImageService tourImageService)
        {
            _tourService = tourService;
            _reservationService = reservationService;
            _reviewService = reviewService;
            _tourPlanService = tourPlanService;
            _tourImageService = tourImageService;
        }


        public async Task<IActionResult> Dashboard()
        {
            var tours = await _tourService.GetAllTourAsync();

            ViewBag.ActiveTourCount = tours.Count(x => x.IsStatus);

            int totalBooked = 0;
            foreach (var tour in tours)
            {
                var count = await _reservationService.GetTotalPersonCountByTourIdAsync(tour.TourId);
                totalBooked += count;
            }
            ViewBag.TotalReservationCount = totalBooked;

            int totalEmpty = tours.Sum(t => t.Capacity) - totalBooked;
            ViewBag.TotalEmptyCapacity = totalEmpty < 0 ? 0 : totalEmpty;

            var allReviews = await _reviewService.GetAllReviewAsync();
            ViewBag.TotalReviewCount = allReviews.Count;

            return View(tours);
        }


        public async Task<IActionResult> TourList()
        {
            var values = await _tourService.GetAllTourAsync();
            return View(values);
        }


        [HttpGet]
        public IActionResult CreateTour() => View();

        [HttpPost]
        public async Task<IActionResult> CreateTour(CreateTourDto createTourDto)
        {
            await _tourService.CreateTourAsync(createTourDto);

            var allTours = await _tourService.GetAllTourAsync();
            var newTour = allTours.LastOrDefault();

            if (newTour != null)
            {
                TempData["IsNewTour"] = true;
                return RedirectToAction("TourDetail", new { id = newTour.TourId });
            }

            return RedirectToAction("TourList");
        }


        [HttpGet]
        public async Task<IActionResult> UpdateTour(string id)
        {
            var value = await _tourService.GetTourByIdAsync(id);
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTour(UpdateTourDto updateTourDto)
        {
            await _tourService.UpdateTourAsync(updateTourDto);
            return RedirectToAction("TourList");
        }


        public async Task<IActionResult> DeleteTour(string id)
        {
            await _tourService.DeleteTourAsync(id);
            return RedirectToAction("TourList");
        }


        public async Task<IActionResult> TourDetail(string id)
        {
            var tour = await _tourService.GetTourByIdAsync(id);
            var plans = await _tourPlanService.GetTourPlanByTourIdAsync(id);
            var images = await _tourImageService.GetImagesByTourIdAsync(id);
            var reservations = await _reservationService.GetAllReservationsAsync();
            var tourReservations = reservations.Where(r => r.TourId == id).ToList();

            ViewBag.TourPlans = plans;
            ViewBag.TourImages = images;
            ViewBag.Reservations = tourReservations;

            ViewBag.IsNewTour = TempData["IsNewTour"] as bool? ?? false;

            return View(tour);
        }

       
        [HttpPost]
        public async Task<IActionResult> CreateTourPlan(CreateTourPlanDto dto)
        {
            await _tourPlanService.CreateTourPlanAsync(dto);
            return RedirectToAction("TourDetail", new { id = dto.TourId });
        }

        
        public async Task<IActionResult> DeleteTourPlan(string planId, string tourId)
        {
            await _tourPlanService.DeleteTourPlanAsync(planId);
            return RedirectToAction("TourDetail", new { id = tourId });
        }

        
        [HttpPost]
        public async Task<IActionResult> SaveTourImage(string TourId, string ImageUrlText, string PixarImageUrl)
        {
            var imageUrls = (ImageUrlText ?? "")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrEmpty(x))
                .Take(6)
                .ToList();

            var dto = new CreateTourImageDto
            {
                TourId = TourId,
                ImageUrl = imageUrls,
                PixarImageUrl = PixarImageUrl?.Trim() ?? ""
            };

            await _tourImageService.CreateTourImageAsync(dto);
            return RedirectToAction("TourDetail", new { id = TourId });
        }
    }
}