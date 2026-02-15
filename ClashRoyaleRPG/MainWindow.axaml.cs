using Avalonia.Controls;
using ClashRoyaleRPG.ViewModels;

namespace ClashRoyaleRPG;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}