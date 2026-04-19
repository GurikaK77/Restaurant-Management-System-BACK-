using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant_Reservation_System.Data.Entities
{
    [Table("Tables")]
    public class RestaurantTable
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public bool IsAvailable { get; set; } = true;

        // Tables => Restaurant
        public Restaurant? Restaurant { get; set; }

        // Tables => Reservations
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
