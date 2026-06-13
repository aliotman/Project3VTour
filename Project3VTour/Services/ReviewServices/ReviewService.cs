using AutoMapper;
using MongoDB.Driver;
using Project3VTour.Dtos.ReviewDtos;
using Project3VTour.Entities;
using Project3VTour.Settings;

namespace Project3VTour.Services.ReviewServices
{
    public class ReviewService : IReviewService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Review> _reviewCollection;

        public ReviewService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client   = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _reviewCollection = database.GetCollection<Review>(
                databaseSettings.ReviewCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultReviewDto>> GetAllReviewAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            createReviewDto.Status = false;
            var value = _mapper.Map<Review>(createReviewDto);
            await _reviewCollection.InsertOneAsync(value);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            await _reviewCollection.FindOneAndReplaceAsync(
                x => x.ReviewId == updateReviewDto.ReviewId, value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<GetReviewByIdDto> GetReviewByIdAsync(string id)
        {
            var value = await _reviewCollection
                .Find(x => x.ReviewId == id)
                .FirstOrDefaultAsync();
            return _mapper.Map<GetReviewByIdDto>(value);
        }

        public async Task<List<ResultReviewByTourIdDto>> GetAllReviewsByTourIdAsync(string id)
        {
            var values = await _reviewCollection
                .Find(x => x.TourId == id && x.Status == true)
                .ToListAsync();
            return _mapper.Map<List<ResultReviewByTourIdDto>>(values);
        }

        public async Task UpdateReviewStatusAsync(string id, bool status)
        {
            var filter = Builders<Review>.Filter.Eq(x => x.ReviewId, id);
            var update = Builders<Review>.Update.Set(x => x.Status, status);
            await _reviewCollection.UpdateOneAsync(filter, update);
        }
    }
}
