using Microsoft.AspNetCore.Mvc;
using Project3VTour.Services.ReviewServices;
using Project3VTour.Services.TourServices;

namespace Project3VTour.Controllers
{
    public class AdminReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly ITourService _tourService;

        public AdminReviewController(
            IReviewService reviewService,
            ITourService tourService)
        {
            _reviewService = reviewService;
            _tourService   = tourService;
        }


        public async Task<IActionResult> ReviewList()
        {
            var reviews = await _reviewService.GetAllReviewAsync();
            var tours   = await _tourService.GetAllTourAsync();
            ViewBag.TourNames = tours.ToDictionary(t => t.TourId, t => t.Title?.Tr ?? "—");
            return View(reviews);
        }


        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction("ReviewList");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReviewStatus(string id, bool status)
        {
            await _reviewService.UpdateReviewStatusAsync(id, status);
            return RedirectToAction("ReviewList");
        }
    }
}
