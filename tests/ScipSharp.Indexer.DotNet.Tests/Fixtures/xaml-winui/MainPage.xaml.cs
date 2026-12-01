namespace WinUIApp;

public sealed partial class MainPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    public MainViewModel ViewModel { get; } = new();

    private void OnAddClick(object sender, EventArgs e)
    {
        ViewModel.Contacts.Add(new Models.Contact { Name = ViewModel.Title });
        addButton.IsEnabled = titleText.Text.Length > 0;
    }
}
