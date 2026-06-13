using Project3VTour.Dtos.ReviewDtos;

namespace Project3VTour.Dtos.TourDtos
{
    public class PagedTourDto
    {
        public List<ResultTourDto> ShowingTours { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int TotalCount { get; set; }
    }
}
