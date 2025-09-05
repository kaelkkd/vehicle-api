using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using VehicleApi.Models;

namespace VehicleApi.Context;

public class DataContext : DbContext
{
    public Dbset<Administrator> Administrators { get; set; }
    public Dbset<Vehicle> Vehicles { get; set; }

    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModel.ChangesWarning));
    }
}