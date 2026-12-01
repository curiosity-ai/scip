using System.Windows;
using System.Windows.Controls;

namespace WpfApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new ViewModels.MainViewModel();
        okButton.IsDefault = true;
    }

    private void OnOkClick(object sender, RoutedEventArgs e) => itemsList.SelectedIndex = -1;

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => search.Clear();
}
