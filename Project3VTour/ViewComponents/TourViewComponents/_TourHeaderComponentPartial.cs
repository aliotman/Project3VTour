using Microsoft.AspNetCore.Mvc;

namespace Project3VTour.ViewComponents.TourViewComponents
{
    public class _TourHeaderComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
