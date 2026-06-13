using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Project3VTour.Dtos.TourDtos
{
    public class TourPlanDto
    {
        [BsonId] //primary key ataması burada BsonId ile yapılır
        [BsonRepresentation(BsonType.ObjectId)] //guide değer ataması yapacak, ID nin türünü belirler, ObjectID türünde
        public string TourId { get; set; }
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
