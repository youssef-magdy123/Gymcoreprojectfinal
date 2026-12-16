using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GymMangment.DAL.Data.Models;

namespace GymMangment.DAL.Data.configurations
{
        // Keep the established public configuration type name for compatibility.
#pragma warning disable CS8981
        public class sessionconfiguration : IEntityTypeConfiguration<Session>
        {
            public void Configure(EntityTypeBuilder<Session> builder)
            {
                builder.ToTable(
                    tb =>
                    {
                        tb.HasCheckConstraint("sessioncapacitycheck", "capacity between 1 and 20");
                        tb.HasCheckConstraint("sessionenddatecheck", "[endTime] > [startTime]");
                    });
            }
        }
#pragma warning restore CS8981
}
