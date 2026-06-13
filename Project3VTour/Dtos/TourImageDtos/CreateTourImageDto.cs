namespace Project3VTour.Dtos.TourImageDtos
{
    public class CreateTourImageDto
    {
        public string TourId { get; set; }
        public List<string> ImageUrl { get; set; }
        public string PixarImageUrl { get; set; }
    }
}