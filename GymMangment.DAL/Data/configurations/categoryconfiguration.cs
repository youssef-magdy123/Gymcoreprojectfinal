using GymMangment.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymMangment.DAL.Data.configurations
{
    internal class Categoryconfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.categoryName)
                .HasMaxLength(50)
                .HasColumnType("varchar(50)")
                .IsRequired();
            builder.Property(c => c.createdat)
                .HasColumnName("createdate")
                .HasDefaultValueSql("getdate()");

            builder.HasData(
                new Category { Id = 1, categoryName = "cardio" },
                new Category { Id = 2, categoryName = "strength" },
                new Category { Id = 3, categoryName = "yoga" },
                new Category { Id = 4, categoryName = "boxing" },
                new Category { Id = 5, categoryName = "crossfit" }
            );

        }
    }
}
