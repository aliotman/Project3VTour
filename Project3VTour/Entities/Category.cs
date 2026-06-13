using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Project3VTour.Entities
{
    public class Category
    {
        [BsonId] //primary key ataması burada BsonId ile yapılır
        [BsonRepresentation(BsonType.ObjectId)] //guide değer ataması yapacak, ID nin türünü belirler, ObjectID türünde
        public string CategoryId { get; set; } //mongodb'de id ler için string
        public string CategoryName { get; set; }
        public bool CategoryStatus { get; set; }
    }
}
