using VehicleApi.Models;
using VehicleApi.Models.DTO;

namespace VehicleApi.Repositories.Contracts;

public interface IAdministratorRepository
{
    Task<IEnumerable<Administrator>> GetAll();
    Task<Administrator> GetById(int id);
    // Task<Administrator> AddAdministrator(Administrator administrator);
    Task<Administrator> UpdateAdministrator(Administrator administrator);
    // Task<bool> DeleteAdministrator(int id);

    Task<Administrator> Login(AdministratorLoginDTO administrator);
    
}