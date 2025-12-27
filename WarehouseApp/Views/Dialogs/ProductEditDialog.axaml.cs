using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using WarehouseApp.Data;
using WarehouseApp.ViewModels;

namespace WarehouseApp.Views.Dialogs;

public partial class ProductEditDialog : Window
{
    private readonly ProductEditViewModel _viewModel;

    public ProductEditDialog(Product? product = null)
    {
        InitializeComponent();
        _viewModel = new ProductEditViewModel(product);
        DataContext = _viewModel;
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.Save())
            Close(true);
        else
        {
            var msgBox = MessageBoxManager.GetMessageBoxStandard(
                new MessageBoxStandardParams
                {
                    ContentTitle = "Ошибка",
                    ContentMessage = "Заполните все обязательные поля!",
                    Icon = MsBox.Avalonia.Enums.Icon.Error,
                    ButtonDefinitions = ButtonEnum.Ok
                });

            await msgBox.ShowAsync();
        }
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}
