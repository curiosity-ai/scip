using System.Collections.ObjectModel;
using System.Windows.Input;

namespace AvaloniaApp.ViewModels;

public sealed class MainWindowViewModel
{
    public string Title { get; } = "Avalonia fixture";

    public string Greeting { get; } = "Welcome to Avalonia!";

    public bool IsBusy { get; set; }

    public ObservableCollection<PersonViewModel> People { get; } = [];

    public ICommand? SaveCommand { get; set; }
}

public sealed class PersonViewModel
{
    public string FullName { get; set; } = "";
}
