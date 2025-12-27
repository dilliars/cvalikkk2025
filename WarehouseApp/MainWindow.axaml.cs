using Avalonia.Controls;
using Avalonia.Interactivity;
using WarehouseApp.Views.Pages;

namespace WarehouseApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NavigateToProducts(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new ProductsPage();
        }

        private void NavigateToWarehouses(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new WarehousesPage(); 
        }

        private void NavigateToSuppliers(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new SuppliersPage(); 
        }

        private void NavigateToDeliveries(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new DeliveriesPage();
        }

        private void NavigateToShipments(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new ShipmentsPage();
        }
    }
}