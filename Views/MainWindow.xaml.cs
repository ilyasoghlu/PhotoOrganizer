using PhotoOrganizer.ViewModels;
using System.Windows;

namespace PhotoOrganizer.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainViewModel();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {

    }
}