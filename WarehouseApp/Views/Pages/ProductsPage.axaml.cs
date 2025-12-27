using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using WarehouseApp.Data;
using WarehouseApp.Services;
using WarehouseApp.ViewModels;
using WarehouseApp.Views.Dialogs;

namespace WarehouseApp.Views.Pages;

public partial class ProductsPage : UserControl
{
    private readonly DbService _db = new();
    private ObservableCollection<ProductViewModel> _products = new();

    public ProductsPage()
    {
        InitializeComponent();
        dgProducts.ItemsSource = _products;
        LoadData();
        LoadCategories();

        tbSearch.TextChanged += (s, e) => FilterProducts();
        cbCategory.SelectionChanged += (s, e) => FilterProducts();
    }

    private void LoadData()
    {
        var query = _db.Context.Products
            .Include(p => p.Category)
            .Include(p => p.StockBalances)
            .AsNoTracking();

        _products.Clear();

        foreach (var p in query.ToList())
        {
            _products.Add(new ProductViewModel
            {
                ProductId = p.ProductId,
                Name = p.Name,
                CategoryName = p.Category.Name,
                Unit = p.Unit,
                MinStock = p.MinStock,
                TotalQuantity = p.StockBalances.Sum(sb => sb.Quantity)
            });
        }
    }

    private void LoadCategories()
    {
        var categories = _db.Context.ProductCategories
            .AsNoTracking()
            .Select(c => new { Id = c.CategoryId, Name = c.Name })
            .ToList();

        cbCategory.ItemsSource = categories;
        cbCategory.SelectedIndex = -1; // "��� ���������"
    }

    private void FilterProducts()
    {
        var search = tbSearch.Text?.Trim().ToLower() ?? "";
        var selectedItem = cbCategory.SelectedItem;
        int? selectedCategoryId = null;
        if (selectedItem != null)
        {
            var idProperty = selectedItem.GetType().GetProperty("Id");
            if (idProperty != null)
            {
                selectedCategoryId = (int?)idProperty.GetValue(selectedItem);
            }
        }

        var filtered = _db.Context.Products
            .Include(p => p.Category)
            .Include(p => p.StockBalances)
            .AsNoTracking()
            .Where(p =>
                (string.IsNullOrEmpty(search) || p.Name.ToLower().Contains(search)) &&
                (!selectedCategoryId.HasValue || p.CategoryId == selectedCategoryId.Value)
            )
            .ToList();

        _products.Clear();
        foreach (var p in filtered)
        {
            _products.Add(new ProductViewModel
            {
                ProductId = p.ProductId,
                Name = p.Name,
                CategoryName = p.Category.Name,
                Unit = p.Unit,
                MinStock = p.MinStock,
                TotalQuantity = p.StockBalances.Sum(sb => sb.Quantity)
            });
        }
    }

    private async void AddProduct_Click(object? sender, RoutedEventArgs e)
    {
        var dialog = new ProductEditDialog(null); // null = �����
        if (await dialog.ShowDialog<bool?>((Window)VisualRoot!) == true)
        {
            LoadData();
        }
    }

    private async void EditProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (dgProducts.SelectedItem is not ProductViewModel vm) return;

        var product = _db.Context.Products.Find(vm.ProductId);
        if (product == null) return;

        var dialog = new ProductEditDialog(product);
        if (await dialog.ShowDialog<bool?>((Window)VisualRoot!) == true)
        {
            LoadData();
        }
    }

    private async void DeleteProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (dgProducts.SelectedItem is not ProductViewModel vm) return;

        var msgBox = MessageBoxManager.GetMessageBoxStandard(
            new MessageBoxStandardParams
            {
                ContentTitle = "������������� ��������",
                ContentMessage = "�� �������, ��� ������ ������� �����?",
                Icon = Icon.Question,
                ButtonDefinitions = ButtonEnum.YesNo
            });

        var result = await msgBox.ShowAsync();

        if (result == ButtonResult.Yes)
        {
           
            var product = _db.Context.Products.Find(vm.ProductId);
            if (product != null)
            {
                _db.Context.Products.Remove(product);
                _db.SaveChanges();
                LoadData();
            }
        }
    }

    private void ResetFilters_Click(object? sender, RoutedEventArgs e)
    {
        tbSearch.Text = "";
        cbCategory.SelectedIndex = -1;
        FilterProducts();
    }
}