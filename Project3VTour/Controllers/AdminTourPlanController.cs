using Microsoft.AspNetCore.Mvc;
using Project3VTour.Dtos.TourPlanDtos;
using Project3VTour.Services.TourPlanServices;

namespace Project3VTour.Controllers
{
    public class AdminTourPlanController : Controller
    {
        private readonly ITourPlanService _tourPlanService;

        public AdminTourPlanController(ITourPlanService tourPlanService)
        {
            _tourPlanService = tourPlanService;
        }


        [HttpGet]
        public async Task<IActionResult> UpdateTourPlan(string id, string tourId)
        {
            var plan = await _tourPlanService.GetTourPlanByIdAsync(id);
            ViewBag.TourId = tourId;
            return View(plan);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateTourPlan(UpdateTourPlanDto dto)
        {
            await _tourPlanService.UpdateTourPlanAsync(dto);
            return RedirectToAction("TourDetail", "AdminTour", new { id = dto.TourId });
        }
    }
}
