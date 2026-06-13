using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Project3VTour.Entities
{
    public class TourImage
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string TourId { get; set; }

        
        public List<string> ImageUrl { get; set; }


        public string PixarImageUrl { get; set; }
    }
}
