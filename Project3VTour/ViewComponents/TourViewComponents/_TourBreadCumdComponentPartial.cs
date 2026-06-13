using Microsoft.AspNetCore.Mvc;

namespace Project3VTour.ViewComponents.TourViewComponents
{
    public class _TourBreadCumdComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
