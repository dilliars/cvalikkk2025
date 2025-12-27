using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

public static class SimpleMessageBox
{
    public static async Task<bool> ShowConfirm(Window owner, string title, string message)
    {
        var dialog = new Window
        {
            Title = title,
            SizeToContent = SizeToContent.WidthAndHeight,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Padding = new Thickness(20),
            MaxWidth = 400,
            CanResize = false
        };

        var text = new TextBlock { Text = message, Margin = new Thickness(0, 0, 0, 20) };
        var yesButton = new Button { Content = "Да", Margin = new Thickness(0, 0, 10, 0) };
        var noButton = new Button { Content = "Нет" };

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(yesButton);
        buttons.Children.Add(noButton);

        var content = new StackPanel();
        content.Children.Add(text);
        content.Children.Add(buttons);

        dialog.Content = content;

        var result = false;
        yesButton.Click += (_, _) => { result = true; dialog.Close(); };
        noButton.Click += (_, _) => dialog.Close();

        await dialog.ShowDialog(owner);
        return result;
    }
}