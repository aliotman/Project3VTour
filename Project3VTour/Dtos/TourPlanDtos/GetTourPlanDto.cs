namespace Project3VTour.Dtos.TourPlanDtos
{
    // Bu dosya projende YOKTU — TourPlan entity ile birebir eşleşiyor.
    // Konum: Dtos/TourPlanDtos/GetTourPlanDto.cs
    public class GetTourPlanDto
    {
        public string TourPlanId { get; set; }
        public string TourId { get; set; }
        public int DayNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
