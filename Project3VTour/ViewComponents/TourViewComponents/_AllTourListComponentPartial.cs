using Microsoft.AspNetCore.Mvc;
using Project3VTour.Services.TourServices;

namespace Project3VTour.ViewComponents.TourViewComponents
{
    public class _AllTourListComponentPartial:ViewComponent
    {
        private readonly ITourService _tourService;

        public _AllTourListComponentPartial(ITourService tourService)
        {
            _tourService = tourService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            int page = 1;
            if (HttpContext.Request.Query.ContainsKey("page"))
            {
                int.TryParse(HttpContext.Request.Query["page"], out page);
            }

            string tourBadge = "all";
            if (HttpContext.Request.Query.ContainsKey("tourBadge"))
            {
                tourBadge = HttpContext.Request.Query["tourBadge"].ToString();
            }

            int pageSize = 6;


            var values = await _tourService.GetPagedToursAsync(page, pageSize, tourBadge);

            return View(values);
        }
    }
}
