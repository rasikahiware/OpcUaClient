//////------------------working code--------------------------
////using Microsoft.EntityFrameworkCore;
////using System;
////using System.IO;
////namespace OpcUaMonitoring
////{
////    public class SensorDataContext : DbContext
////{
////    public DbSet<SensorDataEntity> SensorData { get; set; }

////    protected override void OnConfiguring(DbContextOptionsBuilder options)
////    {
////        // Ensure the folder exists
////        string dbFolder = AppContext.BaseDirectory; // bin/Debug/net9.0
////        Directory.CreateDirectory(dbFolder);
////        string dbPath = Path.Combine(dbFolder, "sensor_data.db");

////        options.UseSqlite($"Data Source={dbPath}");
////    }

////    protected override void OnModelCreating(ModelBuilder modelBuilder)
////    {
////        modelBuilder.Entity<SensorDataEntity>(entity =>
////        {
////            entity.ToTable("SensorData");
////            entity.HasKey(e => e.Id);
////            entity.Property(e => e.MachineType).IsRequired();
////            entity.Property(e => e.SensorType).IsRequired();
////            entity.Property(e => e.Value).IsRequired();
////            entity.Property(e => e.Unit).IsRequired();
////            entity.Property(e => e.Timestamp).IsRequired();
////        });
////    }
////}

////    public class SensorDataEntity
////    {
////        public int Id { get; set; }
////        public string MachineType { get; set; }
////        public string SensorType { get; set; }
////        public double Value { get; set; }
////        public string Unit { get; set; }
////        public DateTime Timestamp { get; set; }
////    }
////}





using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace OpcUaClient
{
    public class SensorDataContext : DbContext
    {
        public DbSet<SensorDataEntity> SensorData { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder options)
        //{
        //    string dbFolder = AppContext.BaseDirectory;
        //    Directory.CreateDirectory(dbFolder);
        //    string dbPath = Path.Combine(dbFolder, "sensor_data.db");
        //    options.UseSqlite($"Data Source={dbPath}");
        //}
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Define the path to the shared database file
            string dbPath = Path.Combine("C:", "Projects", "Shared", "sensor_data.db");

            Console.WriteLine($"Connecting to database at: {dbPath}");  // For debugging purposes

            // Set SQLite connection to the shared database
            options.UseSqlite($"Data Source={dbPath}");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SensorDataEntity>(entity =>
            {
                entity.ToTable("SensorData");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.MachineType).IsRequired();
                entity.Property(e => e.SensorType).IsRequired();
                entity.Property(e => e.Value).IsRequired();
                entity.Property(e => e.Unit).IsRequired();
                entity.Property(e => e.Timestamp).IsRequired();
            });
        }
    }
}
