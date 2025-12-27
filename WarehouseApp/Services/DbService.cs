using Microsoft.EntityFrameworkCore;
using WarehouseApp.Data;

namespace WarehouseApp.Services;

public class DbService
{
    private readonly AppDbContext _context;

    public DbService()
    {
        _context = new AppDbContext();
    }

    public AppDbContext Context => _context;

    public void SaveChanges() => _context.SaveChanges();
}