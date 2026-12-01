using System.Collections.ObjectModel;
using System.Windows.Input;

namespace WpfApp.ViewModels;

public sealed class MainViewModel
{
    public ObservableCollection<ItemViewModel> Items { get; } = [];

    public string Status { get; set; } = "";

    public ICommand? SaveCommand { get; set; }
}

public sealed class ItemViewModel
{
    public string Name { get; set; } = "";

    public ItemDetails Details { get; } = new();
}

public sealed class ItemDetails
{
    public string Description { get; set; } = "";
}
