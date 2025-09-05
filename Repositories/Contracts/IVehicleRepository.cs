using VehicleApi.Models;

namespace VehicleApi.Repositories.Contracts;

public interface IVehicleRepository
{
    Task<IEnumerable<Vehicle>> GetAll();
    Task<Vehicle> GetById(int id);
    Task<Vehicle> CreateVehicle(Vehicle vehicle);
    Task<Vehicle> UpdateVehicle(Vehicle vehicle);
    Task<bool> DeleteVehicle(int id);
}