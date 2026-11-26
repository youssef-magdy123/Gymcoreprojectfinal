using GymMangment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.configurations
{
    internal class HealthRecordConfiguration : IEntityTypeConfiguration<HealthRecord>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<HealthRecord> builder)
        {
            builder.Property(u=>u.bloodType)
                   .HasMaxLength(5);
            builder.Property(u => u.notes)
                   .HasMaxLength(400);
            builder.Property(u => u.height)
                   .HasPrecision(5, 2);
            builder.Property(u => u.weight)
                   .HasPrecision(5, 2);
        }
    }
}
