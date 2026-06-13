namespace Project3VTour.Dtos.TourImageDtos
{
    public class ResultTourImageDto
    {
        public string Id { get; set; }
        public string TourId { get; set; }
        public List<string> ImageUrl { get; set; }
        public string PixarImageUrl { get; set; }
    }
}
