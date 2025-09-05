using Microsoft.EntityFrameworkCore;
using VehicleApi.Models;
using VehicleApi.Context;
using VehicleApi.Repositories.Contracts;

namespace VehicleApi.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly DataContext _context;

    public VehicleRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Vehicle>> GetAll()
    {
        return await _context.Vehicles.ToListAsync();
    }

    public async Task<Vehicle> GetById(int id)
    {
        Vehicle vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle is null) throw new KeyNotFoundException($"The vehicle with ID {id} could not be found.");

        return vehicle;
    }

    public async Task<Vehicle> CreateVehicle(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return vehicle;
    }

    public async Task<Vehicle> UpdateVehicle(Vehicle vehicle)
    {
        _context.Vehicles.Update(vehicle);
        await _context.SaveChangesAsync();

        return vehicle;
    }

    public async Task<bool> DeleteVehicle(int id)
    {
        Vehicle vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle is null) return false;

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();
        return true;
    }
}