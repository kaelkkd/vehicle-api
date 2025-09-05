using VehicleApi.Models;
using VehicleApi.Context;
using Microsoft.EntityFrameworkCore;
using VehicleApi.Models.DTO;
using VehicleApi.Repositories.Contracts;

namespace VehicleApi.Repositories;

public class AdministratorRepository : IAdministratorRepository
{
    private readonly DataContext _context;

    public AdministratorRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Administrator>> GetAll()
    {
        return await _context.Administrators.ToListAsync();
    }

    public async Task<Administrator> GetById(int id)
    {
        Administrator admin = await _context.Administrators.FindAsync(id);
        if (admin is null) throw new KeyNotFoundException($"The admin with ID {id} could not be found");

        return admin;
    }

    public async Task<Administrator> UpdateAdministrator(Administrator administrator)
    {
        _context.Administrators.Update(administrator);
        await _context.SaveChangesAsync();
        return administrator;
    }

    public async Task<Administrator> Login(AdministratorLoginDTO administrator)
    {
        var admin = await _context.Administrators.Where(a => a.Email == administrator.Email &&
                                    a.Password == administrator.Password).FirstOrDefault();
        return admin;
    }

}