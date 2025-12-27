using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using MsBox.Avalonia.Dto;
using MsBox.Avalonia.Enums;
using WarehouseApp.Data;
using WarehouseApp.Services;
using WarehouseApp.ViewModels;

namespace WarehouseApp.Views.Dialogs;

public partial class WarehouseEditDialog : Window
{
    private readonly WarehouseEditViewModel _viewModel;

    public WarehouseEditDialog(Warehouse? warehouse = null)
    {
        InitializeComponent();
        _viewModel = new WarehouseEditViewModel(warehouse);
        DataContext = _viewModel;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (_viewModel.Save())
        {
            Close(true);
        }
        else
        {
            var msgBox = MessageBoxManager.GetMessageBoxStandard(
                new MessageBoxStandardParams
                {
                    ContentTitle = "Ошибка",
                    ContentMessage = "Заполните все обязательные поля!",
                    Icon = Icon.Error,
                    ButtonDefinitions = ButtonEnum.Ok
                });

            await msgBox.ShowDialog(this);
        }
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close(false);
    }
}