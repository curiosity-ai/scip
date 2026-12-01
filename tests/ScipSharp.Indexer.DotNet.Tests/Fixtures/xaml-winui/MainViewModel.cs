using System.Collections.ObjectModel;
using WinUIApp.Models;

namespace WinUIApp;

public sealed class MainViewModel
{
    public string Title { get; set; } = "Contacts";

    public string Status { get; set; } = "";

    public ObservableCollection<Contact> Contacts { get; } = [];

    public bool CanAdd(string text) => text.Length > 0;
}

public sealed class StatusControl
{
    public string Message { get; set; } = "";
}
