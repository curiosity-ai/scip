  using System.Collections.ObjectModel;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^^^^^ reference scip-dotnet nuget . . Collections/
//                         ^^^^^^^^^^^ reference scip-dotnet nuget . . ObjectModel/
  using System.Windows.Input;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
//                     ^^^^^ reference scip-dotnet nuget . . Input/

  namespace WpfApp.ViewModels;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/
//                 ^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/

  public sealed class MainViewModel
//                    ^^^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#
//                                  documentation ```cs\nclass MainViewModel\n```
  {
      public ObservableCollection<ItemViewModel> Items { get; } = [];
//                                ^^^^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/ItemViewModel#
//                                               ^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#Items.
//                                                     documentation ```cs\npublic ObservableCollection<ItemViewModel> MainViewModel.Items { get; }\n```

      public string Status { get; set; } = "";
//                  ^^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#Status.
//                         documentation ```cs\npublic string MainViewModel.Status { get; set; }\n```

      public ICommand? SaveCommand { get; set; }
//           ^^^^^^^^ reference scip-dotnet nuget System.ObjectModel 11.0.0.0 Input/ICommand#
//                     ^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#SaveCommand.
//                                 documentation ```cs\npublic ICommand? MainViewModel.SaveCommand { get; set; }\n```
  }

  public sealed class ItemViewModel
//                    ^^^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/ItemViewModel#
//                                  documentation ```cs\nclass ItemViewModel\n```
  {
      public string Name { get; set; } = "";
//                  ^^^^ definition scip-dotnet nuget . . ViewModels/ItemViewModel#Name.
//                       documentation ```cs\npublic string ItemViewModel.Name { get; set; }\n```

      public ItemDetails Details { get; } = new();
//           ^^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/ItemDetails#
//                       ^^^^^^^ definition scip-dotnet nuget . . ViewModels/ItemViewModel#Details.
//                               documentation ```cs\npublic ItemDetails ItemViewModel.Details { get; }\n```
  }

  public sealed class ItemDetails
//                    ^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/ItemDetails#
//                                documentation ```cs\nclass ItemDetails\n```
  {
      public string Description { get; set; } = "";
//                  ^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/ItemDetails#Description.
//                              documentation ```cs\npublic string ItemDetails.Description { get; set; }\n```
  }
