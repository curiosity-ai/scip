using System.Windows.Input;

namespace MauiApp.ViewModels;

public sealed class MainViewModel
{
    public string Title { get; set; } = "Home";

    public string Greeting { get; set; } = "Hello, World!";

    public List<ItemViewModel> Items { get; } = [];

    public ICommand? RefreshCommand { get; set; }
}

public sealed class ItemViewModel
{
    public string Name { get; set; } = "";
}
