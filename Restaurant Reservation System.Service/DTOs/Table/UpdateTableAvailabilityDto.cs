using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Service.DTOs.Table
{
    public class UpdateTableAvailabilityDto
    {
        public int Id { get; set; }
        public bool IsAvailable { get; set; }
    }
}
