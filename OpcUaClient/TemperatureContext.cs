//-----------------Working Code-----------------
using Microsoft.EntityFrameworkCore;
using System;

public class TemperatureContext : DbContext
{
    public DbSet<TemperatureEntity> Temperatures { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        //=> options.UseSqlite("Data Source=temperature.db");
        => options.UseSqlite("Data Source=./bin/Debug/net9.0/temperature.db");

}

public class TemperatureEntity
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public double Value { get; set; }
}
