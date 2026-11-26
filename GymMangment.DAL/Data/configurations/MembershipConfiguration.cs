using GymMangment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.configurations
{
    internal class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Membership> builder)
        {
            builder.HasKey(u => u.Id);
            builder.Property(u=>u.createdat)
                .HasColumnName("startdate")
                .HasDefaultValueSql("getdate()");
        }
    }
}
