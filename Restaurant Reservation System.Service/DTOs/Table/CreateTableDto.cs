using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Restaurant_Reservation_System.Service.DTOs.Table
{
    public class CreateTableDto
    {
       
            public int RestaurantId { get; set; }

            public bool IsAvailable { get; set; } = true;
       
    }
}
