using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using WarehouseApp.Data;
using WarehouseApp.Services;
using WarehouseApp.ViewModels;
using WarehouseApp.Views.Dialogs;

namespace WarehouseApp.Views.Pages;

public partial class WarehousesPage : UserControl
{
    private readonly DbService _db = new();
    public ObservableCollection<WarehouseViewModel> Warehouses { get; } = new();

    public WarehousesPage()
    {
        InitializeComponent();
        DataContext = this; 

        dgWarehouses.ItemsSource = Warehouses;
        LoadWarehouses();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void LoadWarehouses()
    {
        var warehouses = _db.Context.Warehouses
            .AsNoTracking()
            .Select(w => new WarehouseViewModel
            {
                WarehouseId = w.WarehouseId,
                Name = w.Name,
                Address = w.Address
            })
            .ToList();

        Warehouses.Clear();
        foreach (var w in warehouses)
        {
            Warehouses.Add(w);
        }
    }

    private void SearchWarehouse_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var search = tbSearchWarehouse.Text?.Trim().ToLower() ?? "";

        var filtered = _db.Context.Warehouses
            .AsNoTracking()
            .Where(w => string.IsNullOrEmpty(search) || w.Name.ToLower().Contains(search))
            .Select(w => new WarehouseViewModel
            {
                WarehouseId = w.WarehouseId,
                Name = w.Name,
                Address = w.Address
            })
            .ToList();

        Warehouses.Clear();
        foreach (var w in filtered)
        {
            Warehouses.Add(w);
        }
    }

    private async void AddWarehouse_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new WarehouseEditDialog(null); // null = новый склад
        var result = await dialog.ShowDialog<bool?>((Window)VisualRoot!);
        if (result == true)
        {
            LoadWarehouses();
        }
    }

    private async void EditWarehouse_Click(object? sender, RoutedEventArgs e)
    {
        if (dgWarehouses.SelectedItem is not WarehouseViewModel vm) return;

        var warehouse = _db.Context.Warehouses.Find(vm.WarehouseId);
        if (warehouse == null) return;

        var dialog = new WarehouseEditDialog(warehouse);
        var result = await dialog.ShowDialog<bool?>((Window)VisualRoot!);
        if (result == true)
        {
            LoadWarehouses();
        }
    }

    private async void DeleteWarehouse_Click(object? sender, RoutedEventArgs e)
    {
        if (dgWarehouses.SelectedItem is not WarehouseViewModel vm) return;

        var hasZones = _db.Context.StorageZones.Any(z => z.WarehouseId == vm.WarehouseId);
        if (hasZones)
        {
            var msgBox = MessageBoxManager.GetMessageBoxStandard(
                new MessageBoxStandardParams
                {
                    ContentTitle = "Ошибка",
                    ContentMessage = "Нельзя удалить склад — есть связанные зоны хранения.",
                    Icon = Icon.Error,
                    ButtonDefinitions = ButtonEnum.Ok
                });

            await msgBox.ShowAsync();  // ← ShowAsync (без параметров)
            return;
        }

        var confirm = await MessageBoxManager.GetMessageBoxStandard(
            new MessageBoxStandardParams
            {
                ContentTitle = "Подтверждение",
                ContentMessage = "Удалить склад?",
                Icon = Icon.Question,
                ButtonDefinitions = ButtonEnum.YesNo
            }).ShowAsync((Window)VisualRoot!);

        if (confirm == ButtonResult.Yes)
        {
            var warehouse = _db.Context.Warehouses.Find(vm.WarehouseId);
            if (warehouse != null)
            {
                _db.Context.Warehouses.Remove(warehouse);
                _db.SaveChanges();
                LoadWarehouses();
            }
        }
    }

    private void ResetFilters_Click(object? sender, RoutedEventArgs e)
    {
        tbSearchWarehouse.Text = "";
        LoadWarehouses();
    }
}