namespace Project3VTour.Dtos.TourDtos
{
    public class CreateTourDto
    {
        public LocalizedString Title { get; set; }
        public string Description { get; set; }
        public string CoverImageUrl { get; set; }
        public int Badge { get; set; }
        public int DayCount { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public bool IsStatus { get; set; }
    }
}
