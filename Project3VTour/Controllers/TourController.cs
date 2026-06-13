using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Project3VTour.Dtos.ReservationDtos;
using Project3VTour.Dtos.ReviewDtos;
using Project3VTour.Dtos.TourDtos;
using Project3VTour.Services.ReservationServices;
using Project3VTour.Services.ReviewServices;
using Project3VTour.Services.TourImageServices;
using Project3VTour.Services.TourPlanServices;
using Project3VTour.Services.TourServices;

namespace Project3VTour.Controllers
{
    public class TourController : Controller
    {
        private readonly ITourService _tourService;
        private readonly ITourPlanService _tourPlanService;
        private readonly IReviewService _reviewService;
        private readonly IReservationService _reservationService;
        private readonly ITourImageService _tourImageService;

        public TourController(
            ITourService tourService,
            ITourPlanService tourPlanService,
            IReviewService reviewService,
            IReservationService reservationService,
            ITourImageService tourImageService)
        {
            _tourService = tourService;
            _tourPlanService = tourPlanService;
            _reviewService = reviewService;
            _reservationService = reservationService;
            _tourImageService = tourImageService;
        }
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(
                    new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );
            return LocalRedirect(returnUrl);
        }
        public IActionResult TourList()
        {
            return View();
        }
        public async Task<IActionResult> TourSingle(string id)
        {
            var value = await _tourService.GetTourByIdAsync(id);
            if (value == null)
                return RedirectToAction("TourList");

            value.CurrentReservationCount =
                await _reservationService.GetTotalPersonCountByTourIdAsync(id);

            ViewBag.Plans = await _tourPlanService.GetTourPlanByTourIdAsync(id);
            ViewBag.Reviews = await _reviewService.GetAllReviewsByTourIdAsync(id);
            ViewBag.TourGallery = await _tourImageService.GetImagesByTourIdAsync(id);

            return View(value);
        }


        [HttpPost]
        public async Task<IActionResult> MakeReservation(CreateReservationDto dto)
        {
            var tour = await _tourService.GetTourByIdAsync(dto.TourId);
            if (tour == null)
                return Json(new { success = false, message = "Tur bulunamadı." });

            var currentCount = await _reservationService
                .GetTotalPersonCountByTourIdAsync(dto.TourId);

            if (currentCount + dto.PersonCount > tour.Capacity)
                return Json(new { success = false, message = "Yeterli kontenjan kalmamıştır!" });

            await _reservationService.CreateReservationAsync(dto);
            return Json(new { success = true, message = "Rezervasyonunuz başarıyla alındı!" });
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(CreateReviewDto createReviewDto)
        {
            createReviewDto.ReviewDate = DateTime.Now;
            createReviewDto.Status = false;
            await _reviewService.CreateReviewAsync(createReviewDto);
            return Json(new { success = true, message = "Yorumunuz alındı, incelendikten sonra yayınlanacaktır." });
        }
    }
}