using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Project3VTour.Entities
{
    public class Review
    {
        [BsonId] //primary key ataması burada BsonId ile yapılır
        [BsonRepresentation(BsonType.ObjectId)] //guide değer ataması yapacak, ID nin türünü belirler, ObjectID türünde
        public string ReviewId { get; set; }
        public string NameSurname { get; set; }
        public string Detail { get; set; }
        public int Score { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool Status { get; set; }
        public string TourId { get; set; }
    }
}
