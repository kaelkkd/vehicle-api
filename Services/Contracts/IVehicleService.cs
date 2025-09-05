using VehicleApi.Models;
using VehicleApi.Models.DTO;

namespace VehicleApi.Services;

public interface IVehicleService
{
    Task<IEnumerable<Vehicle>> GetAllVehicles();
    Task<Vehicle> SearchById(int id);
    Task<Vehicle> AddVehicle(ReqVehicleDTO vehicle);
    Task<Vehicle> UpdateVehicle(int id, ReqVehicleDTO vehicle);
    Task<bool> Delete(int id);
}