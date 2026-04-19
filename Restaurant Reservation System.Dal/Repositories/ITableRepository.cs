using Microsoft.EntityFrameworkCore;
using Restaurant_Reservation_System.Data;
using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Data.Infrastructure;

namespace Restaurant_Reservation_System.Dal.Repositories
{
    public interface ITableRepository : IBaseRepository<RestaurantTable>
    {
        Task<IEnumerable<RestaurantTable>> GetAllByRestaurantIdAsync(int restaurantId);
        Task<IEnumerable<RestaurantTable>> GetAvailableByRestaurantIdAsync(int restaurantId);
    }

    public class TableRepository : BaseRepository<RestaurantTable>, ITableRepository
    {
        private readonly RestaurantContext _context;

        public TableRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RestaurantTable>> GetAllByRestaurantIdAsync(int restaurantId)
        {
            return await _context.RestaurantTables
                .Where(t => t.RestaurantId == restaurantId)
                .ToListAsync();
        }

        public async Task<IEnumerable<RestaurantTable>> GetAvailableByRestaurantIdAsync(int restaurantId)
        {
            return await _context.RestaurantTables
                .Where(t => t.RestaurantId == restaurantId && t.IsAvailable)
                .ToListAsync();
        }
    }
}
