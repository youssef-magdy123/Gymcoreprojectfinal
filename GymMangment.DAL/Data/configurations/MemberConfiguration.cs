using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GymMangment.DAL.Data.Models;

namespace GymMangment.DAL.Data.configurations
{
    internal class MemberConfiguration : Gymuserconfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(u=>u.createdat)
                .HasColumnName("joindate")
                .HasDefaultValueSql("getdate()");    

            base.Configure(builder);
        }
    }
}
