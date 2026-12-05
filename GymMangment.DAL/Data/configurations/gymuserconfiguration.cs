using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GymMangment.DAL.Data.Models;

namespace GymMangment.DAL.Data.configurations
{
    internal class Gymuserconfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(u => u.Name)
                .HasMaxLength(50)
                .HasColumnType("varchar");
            builder.Property(u => u.Email)
                .HasMaxLength(100)
                .HasColumnType("varchar");
            builder.HasIndex(u => u.Email)
                .IsUnique();
            builder.HasIndex(u => u.phone)
                .IsUnique();


            builder.ToTable(tb =>
            {

                tb.HasCheckConstraint("emailcheck", "[Email] LIKE '%_@_%._%'");
                tb.HasCheckConstraint("phonecheck", "phone LIKE '010%' or phone LIKE '011%' or phone LIKE '012%' or phone LIKE '015%'");
            });
            builder.OwnsOne(u => u.Address, a =>
            {
                a.Property(a => a.Country)
                    .HasMaxLength(50)
                    .HasColumnType("varchar");
                a.Property  (a => a.City)
                    .HasMaxLength(50)
                    .HasColumnType("varchar");
                a.Property(a => a.Street)
                    .HasMaxLength(50)
                    .HasColumnType("varchar");
                a.Property(a => a.BuildingNumber)
                    .HasMaxLength(10)
                    .HasColumnType("varchar");
            });
        }
    }
}
