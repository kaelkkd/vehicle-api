using VehicleApi.Models;
using VehicleApi.Models.DTO;

namespace VehicleApi.Services;

public interface IAdministratorService
{
    Task<Administrator> Login(AdministratorLoginDTO credentials);
    Task<Administrator> SearchById(int id);
    Task<IEnumerable<Administrator>> GetAll();
    Task<Administrator> UpdateAdministrator(ReqAdministratorDTO administrator, int id);
}