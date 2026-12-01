namespace AvaloniaApp.Views;

public partial class MainWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnSaveClick(object? sender, EventArgs e) => SaveButton.Focus();

    public object? Selected => People.SelectedItem;
}
