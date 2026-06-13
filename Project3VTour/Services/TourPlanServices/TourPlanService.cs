using AutoMapper;
using MongoDB.Driver;
using Project3VTour.Dtos.TourPlanDtos;
using Project3VTour.Entities;
using Project3VTour.Settings;

namespace Project3VTour.Services.TourPlanServices
{
    public class TourPlanService : ITourPlanService
    {
        private readonly IMongoCollection<TourPlan> _tourPlanCollection;
        private readonly IMapper _mapper;

        public TourPlanService(IMapper mapper, IDatabaseSettings _databaseSettings)
        {
            var client = new MongoClient(_databaseSettings.ConnectionString);
            var database = client.GetDatabase(_databaseSettings.DatabaseName);
            _tourPlanCollection = database.GetCollection<TourPlan>(
                _databaseSettings.TourPlanCollectionName);
            _mapper = mapper;
        }

        public async Task<List<GetTourPlanDto>> GetTourPlanByTourIdAsync(string tourId)
        {
            var values = await _tourPlanCollection
                .Find(x => x.TourId == tourId)
                .ToListAsync();
            return _mapper.Map<List<GetTourPlanDto>>(values);
        }

        public async Task CreateTourPlanAsync(CreateTourPlanDto createTourPlanDto)
        {
            var value = _mapper.Map<TourPlan>(createTourPlanDto);
            await _tourPlanCollection.InsertOneAsync(value);
        }

        public async Task UpdateTourPlanAsync(UpdateTourPlanDto updateTourPlanDto)
        {
            var value = _mapper.Map<TourPlan>(updateTourPlanDto);
            await _tourPlanCollection.FindOneAndReplaceAsync(
                x => x.TourPlanId == updateTourPlanDto.TourPlanId, value);
        }

        public async Task DeleteTourPlanAsync(string id)
        {
            await _tourPlanCollection.DeleteOneAsync(x => x.TourPlanId == id);
        }


        public async Task<GetTourPlanDto> GetTourPlanByIdAsync(string id)
        {
            var value = await _tourPlanCollection
                .Find(x => x.TourPlanId == id)
                .FirstOrDefaultAsync();
            return _mapper.Map<GetTourPlanDto>(value);
        }


        public async Task<UpdateTourPlanDto> GetByIdTourPlanAsync(string id)
        {
            var value = await _tourPlanCollection
                .Find(x => x.TourPlanId == id)
                .FirstOrDefaultAsync();
            return _mapper.Map<UpdateTourPlanDto>(value);
        }
    }
}