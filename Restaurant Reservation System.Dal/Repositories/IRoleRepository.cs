using Restaurant_Reservation_System.Data;
using Restaurant_Reservation_System.Data.Entities;
using Restaurant_Reservation_System.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantProject.DAL.Repositories
{
    public interface IRoleRepository : IBaseRepository<Role>
    {
    }
    public class RoleRepository : BaseRepository<Role>, IRoleRepository
    {
        private readonly RestaurantContext _context;
        public RoleRepository(RestaurantContext context) : base(context)
        {
            _context = context;
        }
    }
}
