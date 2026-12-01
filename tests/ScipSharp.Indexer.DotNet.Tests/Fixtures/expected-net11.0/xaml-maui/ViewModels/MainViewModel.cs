  using System.Windows.Input;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
//                     ^^^^^ reference scip-dotnet nuget . . Input/

  namespace MauiApp.ViewModels;
//          ^^^^^^^ reference scip-dotnet nuget . . MauiApp/
//                  ^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/

  public sealed class MainViewModel
//                    ^^^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#
//                                  documentation ```cs\nclass MainViewModel\n```
  {
      public string Title { get; set; } = "Home";
//                  ^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#Title.
//                        documentation ```cs\npublic string MainViewModel.Title { get; set; }\n```

      public string Greeting { get; set; } = "Hello, World!";
//                  ^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#Greeting.
//                           documentation ```cs\npublic string MainViewModel.Greeting { get; set; }\n```

      public List<ItemViewModel> Items { get; } = [];
//                ^^^^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/ItemViewModel#
//                               ^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#Items.
//                                     documentation ```cs\npublic List<ItemViewModel> MainViewModel.Items { get; }\n```

      public ICommand? RefreshCommand { get; set; }
//           ^^^^^^^^ reference scip-dotnet nuget System.ObjectModel 11.0.0.0 Input/ICommand#
//                     ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainViewModel#RefreshCommand.
//                                    documentation ```cs\npublic ICommand? MainViewModel.RefreshCommand { get; set; }\n```
  }

  public sealed class ItemViewModel
//                    ^^^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/ItemViewModel#
//                                  documentation ```cs\nclass ItemViewModel\n```
  {
      public string Name { get; set; } = "";
//                  ^^^^ definition scip-dotnet nuget . . ViewModels/ItemViewModel#Name.
//                       documentation ```cs\npublic string ItemViewModel.Name { get; set; }\n```
  }
