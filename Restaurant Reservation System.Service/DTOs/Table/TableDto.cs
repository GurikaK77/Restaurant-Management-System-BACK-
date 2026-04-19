using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Service.DTOs.Table
{
    public class TableDto
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public bool IsAvailable { get; set; }
    }
}
