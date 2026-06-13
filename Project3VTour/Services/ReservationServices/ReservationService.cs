using AutoMapper;
using MongoDB.Driver;
using Project3VTour.Dtos.ReservationDtos;
using Project3VTour.Entities;
using Project3VTour.Settings;

namespace Project3VTour.Services.ReservationServices
{
    public class ReservationService : IReservationService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Reservation> _reservationCollection;

        public ReservationService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _reservationCollection = database.GetCollection<Reservation>(databaseSettings.ReservationCollectionName);
            _mapper = mapper;
        }

        public async Task CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var value = _mapper.Map<Reservation>(createReservationDto);
            await _reservationCollection.InsertOneAsync(value);
        }

        public async Task<int> GetTotalPersonCountByTourIdAsync(string tourId)
        {
            var values = await _reservationCollection
                .Find(x => x.TourId == tourId)
                .ToListAsync();
            return values.Sum(x => x.PersonCount);
        }

        public async Task<List<ResultReservationDto>> GetAllReservationsAsync()
        {
            var values = await _reservationCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReservationDto>>(values);
        }

        public async Task DeleteReservationAsync(string id)
        {
            await _reservationCollection.DeleteOneAsync(x => x.ReservationId == id);
        }

        public async Task<ResultReservationDto> GetReservationByIdAsync(string id)
        {
            var value = await _reservationCollection
                .Find(x => x.ReservationId == id)
                .FirstOrDefaultAsync();
            return _mapper.Map<ResultReservationDto>(value);
        }
    }
}