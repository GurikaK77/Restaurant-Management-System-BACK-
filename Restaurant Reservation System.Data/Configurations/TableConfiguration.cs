using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restaurant_Reservation_System.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant_Reservation_System.Data.Configurations
{
    public class TableConfiguration : IEntityTypeConfiguration<RestaurantTable>
    {
        public void Configure(EntityTypeBuilder<RestaurantTable> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.IsAvailable)
                   .IsRequired()
                   .HasDefaultValue(true);

            // Table => Restaurant (Many-to-One)
            builder.HasOne(t => t.Restaurant)
                   .WithMany(r => r.Tables)
                   .HasForeignKey(t => t.RestaurantId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
