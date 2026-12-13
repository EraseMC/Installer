using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using EraseLauncher.ViewModels;

namespace EraseLauncher.Views;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    protected override void OnClosing(CancelEventArgs e)
    {
        if (DataContext is MainViewModel viewModel && !viewModel.TryRequestClose())
        {
            e.Cancel = true;
        }

        base.OnClosing(e);
    }

    private void TitleBar_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void Minimize_OnClick(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Close_OnClick(object sender, RoutedEventArgs e) => Close();
}
