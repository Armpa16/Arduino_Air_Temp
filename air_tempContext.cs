using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;

namespace air_temp.Models
{
    public partial class air_tempContext : DbContext
    {
        public air_tempContext()
        {
        }

        public air_tempContext(DbContextOptions<air_tempContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Temp> Temps { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                //optionsBuilder.UseSqlServer("Server=DESKTOP-M5H43DK\\SQLEXPRESS;Database=air_temp;Trusted_Connection=True;");
                optionsBuilder.UseSqlServer("Server=172.16.20.119,1433;Database=temp_senser_279;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Temp>(entity =>
            {
                

                entity.ToTable("temp_table_279");

                entity.HasKey(e => e.id_279);

                entity.Property(e => e.id_279).HasColumnName("id_279");

                entity.Property(e => e.sensor_name_279)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("sensor_name_279");

                entity.Property(e => e.sensor_location_279)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("sensor_location_279");

                entity.Property(e => e.temp_value_279)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("temp_value_279");



            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
