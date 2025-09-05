using System.Threading.Tasks;
using VehicleApi.Models;
using VehicleApi.Models.DTO;
using VehicleApi.Repositories.Contracts;

namespace VehicleApi.Services;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository;

    public VehicleService(IVehicleRepository repository)
    {
        _vehicleRepository = repository;
    }

    public async Task<IEnumerable<Vehicle>> GetAllVehicles()
    {
        return await _vehicleRepository.GetAll();
    }

    public async Task<Vehicle> SearchById(int id)
    {
        Vehicle vehicle = await _vehicleRepository.GetById(id);
        if (vehicle is null) throw new BadHttpRequestException("Vehicle not found.");

        return vehicle;
    }

    public async Task<Vehicle> AddVehicle(ReqVehicleDTO vehicle)
    {
        Vehicle newVehicle = new Vehicle
        {
            Model = vehicle.Model,
            Brand = vehicle.Brand,
            Year = vehicle.Year
        };

        return await _vehicleRepository.CreateVehicle(newVehicle);
    }

    public async Task<bool> Delete(int id)
    {
        Vehicle vehicle = await _vehicleRepository.GetById(id);
        if (vehicle is null) throw new BadHttpRequestException("Vehicle not found");

        return await _vehicleRepository.DeleteVehicle(vehicle.Id);
    }

    public async Task<Vehicle> UpdateVehicle(int id, ReqVehicleDTO vehicle)
    {
        Vehicle existingVehicle = await _vehicleRepository.GetById(id);
        if (existingVehicle is null) throw new BadHttpRequestException("The vehicle does not exist.");

        existingVehicle.Model = vehicle.Model ?? existingVehicle.Model;
        existingVehicle.Brand = vehicle.Brand ?? existingVehicle.Brand;
        existingVehicle.Year = vehicle.Year;

        return await _vehicleRepository.UpdateVehicle(existingVehicle);
    }
}
