using AutoMapper;
using Restaurant_Reservation_System.Dal.Repositories;
using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Service.DTOs.Table;
using Restaurant_Reservation_System.Service.Interfaces;

namespace Restaurant_Reservation_System.Service.Services
{
    public class TableService : ITableService
    {
        private readonly ITableRepository _tableRepository;
        private readonly IMapper _mapper;

        public TableService(ITableRepository tableRepository, IMapper mapper)
        {
            _tableRepository = tableRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TableDto>> GetAllByRestaurantIdAsync(int restaurantId)
        {
            var tables = await _tableRepository.GetAllByRestaurantIdAsync(restaurantId);

            return _mapper.Map<IEnumerable<TableDto>>(tables);
        }

        public async Task<TableDto?> GetByIdAsync(int id)
        {
            var table = await _tableRepository.GetByIdAsync(id);

            if (table == null)
                return null;

            return _mapper.Map<TableDto>(table);
        }

        public async Task<IEnumerable<TableDto>> GetAvailableByRestaurantIdAsync(int restaurantId)
        {
            var tables = await _tableRepository.GetAvailableByRestaurantIdAsync(restaurantId);

            return _mapper.Map<IEnumerable<TableDto>>(tables);
        }

        public async Task UpdateAsync(UpdateTableAvailabilityDto tableDto)
        {
            var table = await _tableRepository.GetByIdAsync(tableDto.Id);

            if (table == null)
                throw new KeyNotFoundException($"Table with id {tableDto.Id} not found.");

           
            table.IsAvailable = tableDto.IsAvailable;

            await _tableRepository.UpdateAsync(table);
        }

        public async Task<TableDto> CreateAsync(CreateTableDto tableDto)
        {
            if (tableDto == null)
                throw new ArgumentNullException(nameof(tableDto));

            var tableEntity = _mapper.Map<RestaurantTable>(tableDto);

            await _tableRepository.AddAsync(tableEntity);

            var result = _mapper.Map<TableDto>(tableEntity);

            return result;
        }
    }
}
