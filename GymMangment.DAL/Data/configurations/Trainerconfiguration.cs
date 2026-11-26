using GymMangment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.configurations
{
    internal class Trainerconfiguration : Gymuserconfiguration<Trainer>
    {
        public new void configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(u => u.createdat)
                .HasColumnName("hiredate")
                .HasDefaultValueSql("getdate()");
            base.Configure(builder);
        }
        
    }
}
