using Restaurant_Reservation_System.Data;
using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Dal.Repositories
{
    public interface IMenuItemRepository : IBaseRepository<MenuItem>
    {
    }
    public class MenuItemRepository : BaseRepository<MenuItem>, IMenuItemRepository
    {
        private readonly RestaurantContext _context;
        public MenuItemRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }
    }
}
