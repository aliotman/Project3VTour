namespace Project3VTour.Dtos.CategoryDtos
{
    public class GetCategoryByIdDto
    {
        public string CategoryId { get; set; } //mongodb'de id ler için string
        public string CategoryName { get; set; }
        public bool CategoryStatus { get; set; }
    }
}
