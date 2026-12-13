using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using EraseLauncher.ViewModels;

namespace EraseLauncher.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // Keep the entire launcher in the work area on scaled laptop displays.
        var workArea = SystemParameters.WorkArea;
        var scale = Math.Min(1, Math.Min(workArea.Width / Width, workArea.Height / Height));
        Width *= scale;
        Height *= scale;
    }

    private void DialogAction_OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is true && sender is UIElement action)
        {
            Dispatcher.InvokeAsync(() =>
            {
                if (action.IsVisible) action.Focus();
            }, System.Windows.Threading.DispatcherPriority.Input);
        }
    }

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
