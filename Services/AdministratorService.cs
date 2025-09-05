using System.Text;
using VehicleApi.Models;
using VehicleApi.Models.DTO;
using System.Security.Cryptography;
using System.Security.Authentication;
using VehicleApi.Repositories.Contracts;

namespace VehicleApi.Services;

public class AdministratorService : IAdministratorService
{
    private readonly IAdministratorRepository _administratorRepository;

    public AdministratorService(IAdministratorRepository administratorRepository)
    {
        _administratorRepository = administratorRepository;
    }

    public string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    public async Task<Administrator> Login(AdministratorLoginDTO credentials)
    {
        var admin = await _administratorRepository.Login(credentials);
        if (admin is null) throw new InvalidCredentialException("The account does not exist.");

        return admin;
    }

    public async Task<Administrator> SearchById(int id)
    {
        Administrator admin = await _administratorRepository.GetById(id);
        if (admin is null) throw new BadHttpRequestException("Admin not found");

        return admin;
    }

    public async Task<IEnumerable<Administrator>> GetAll()
    {
        return await _administratorRepository.GetAll();
    }

    public async Task<Administrator> UpdateAdministrator(ReqAdministratorDTO administrator, int id)
    {
        var existingAdmin = await _administratorRepository.GetById(id);
        if (existingAdmin is null) throw new BadHttpRequestException("Admin not found");

        existingAdmin.Email = administrator.Email ?? existingAdmin.Email;
        existingAdmin.Name = administrator.Name ?? existingAdmin.Name;
        existingAdmin.Password = administrator.Password ?? existingAdmin.Password;

        return await _administratorRepository.UpdateAdministrator(existingAdmin);
    }
}
