using AutoMapper;
using MongoDB.Driver;
using Project3VTour.Dtos.TourDtos;
using Project3VTour.Entities;
using Project3VTour.Settings;

namespace Project3VTour.Services.TourServices
{
    public class TourService : ITourService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Tour> _tourCollection;
        private readonly IMongoCollection<Review> _reviewCollection;

        public TourService(IMapper mapper, IDatabaseSettings _databaseSettings)
        {
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _tourCollection = database.GetCollection<Tour>(_databaseSettings.TourCollectionName);
            _reviewCollection = database.GetCollection<Review>(_databaseSettings.ReviewCollectionName);
            _mapper = mapper;
        }

        public async Task CreateTourAsync(CreateTourDto createTourDto)
        {
            var value = _mapper.Map<Tour>(createTourDto);
            await _tourCollection.InsertOneAsync(value);
        }

        public async Task DeleteTourAsync(string id)
        {
            await _tourCollection.DeleteOneAsync(x => x.TourId == id);
        }

        public async Task<List<ResultTourDto>> GetAllTourAsync()
        {
            var values = await _tourCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultTourDto>>(values);
        }

        public async Task<GetTourByIdDto> GetTourByIdAsync(string id)
        {
            var value = await _tourCollection.Find(x => x.TourId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetTourByIdDto>(value);
        }

        public async Task<GetTourByIdDto> GetTourDetailByIdAsync(string id)
        {
            var value = await _tourCollection.Find(x => x.TourId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetTourByIdDto>(value);
        }

        public async Task<PagedTourDto> GetPagedToursAsync(int page, int pageSize, string tourBadge = "all")
        {
            var filterBuilder = Builders<Tour>.Filter;
            var filter = filterBuilder.Eq(x => x.IsStatus, true);

            if (!string.IsNullOrEmpty(tourBadge) && tourBadge != "all")
            {
                if (int.TryParse(tourBadge, out int badgeValue))
                    filter = filter & filterBuilder.Eq(x => x.Badge, badgeValue);
            }

            var totalCount = await _tourCollection.CountDocumentsAsync(filter);
            var values = await _tourCollection
                .Find(filter)
                .Skip((page - 1) * pageSize)
                .Limit(pageSize)
                .ToListAsync();

            var mappedValues = _mapper.Map<List<ResultTourDto>>(values);
            foreach (var tour in mappedValues)
            {
                var reviewCount = await _reviewCollection.CountDocumentsAsync(x => x.TourId == tour.TourId);
                tour.ReviewCount = (int)reviewCount;
            }

            return new PagedTourDto
            {
                ShowingTours = mappedValues,
                CurrentPage = page,
                TotalCount = (int)totalCount,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
            };
        }

        public async Task UpdateTourAsync(UpdateTourDto updateTourDto)
        {
            var values = _mapper.Map<Tour>(updateTourDto);
            await _tourCollection.FindOneAndReplaceAsync(x => x.TourId == updateTourDto.TourId, values);
        }
    }
}
