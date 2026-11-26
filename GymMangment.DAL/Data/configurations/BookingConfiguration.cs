using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GymMangment.DAL.Data.Models;

namespace GymMangment.DAL.Data.configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Booking> builder)
        {
            builder.Ignore(u => u.Id);
            builder.Property(u => u.createdat)
                .HasColumnName("bookingdate")
                .HasDefaultValueSql("getdate()");
            builder.HasKey(x => new { x.memberId, x.sessionId });
        }
    }
}
