using System.Windows.Controls;

namespace WpfApp.Controls;

public partial class SearchBox : UserControl
{
    public SearchBox() => InitializeComponent();

    public void Clear() => queryBox.Clear();

    private void OnQueryChanged(object sender, TextChangedEventArgs e)
    {
    }
}
