using WarehouseApp.Data;
using WarehouseApp.Services;

namespace WarehouseApp.ViewModels;

public class WarehouseEditViewModel
{
    private readonly DbService _db = new();

    public Warehouse Warehouse { get; }
    public bool IsNew => Warehouse.WarehouseId == 0;

    public string Name
    {
        get => Warehouse.Name;
        set => Warehouse.Name = value;
    }

    public string Address
    {
        get => Warehouse.Address;
        set => Warehouse.Address = value;
    }

    public WarehouseEditViewModel(Warehouse? warehouse = null)
    {
        Warehouse = warehouse ?? new Warehouse();
    }

    public bool Save()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Address))
            return false;

        if (IsNew)
            _db.Context.Warehouses.Add(Warehouse);
        else
            _db.Context.Warehouses.Update(Warehouse);

        _db.SaveChanges();
        return true;
    }
}