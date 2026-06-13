using AutoMapper;
using MongoDB.Driver;
using Project3VTour.Dtos.TourImageDtos;
using Project3VTour.Entities;
using Project3VTour.Settings;

namespace Project3VTour.Services.TourImageServices
{
    public class TourImageService : ITourImageService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<TourImage> _tourImageCollection;

        public TourImageService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _tourImageCollection = database.GetCollection<TourImage>(
                databaseSettings.TourImageCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultTourImageDto>> GetAllImagesAsync()
        {
            var values = await _tourImageCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultTourImageDto>>(values);
        }
        public async Task<ResultTourImageDto> GetImagesByTourIdAsync(string tourId)
        {
            var value = await _tourImageCollection
                .Find(x => x.TourId == tourId)
                .FirstOrDefaultAsync();
            return _mapper.Map<ResultTourImageDto>(value);
        }

        public async Task CreateTourImageAsync(CreateTourImageDto createTourImageDto)
        {
            var value = _mapper.Map<TourImage>(createTourImageDto);
            await _tourImageCollection.InsertOneAsync(value);
        }

        public async Task DeleteTourImageAsync(string id)
        {
            await _tourImageCollection.DeleteOneAsync(x => x.Id == id);
        }
    }
}