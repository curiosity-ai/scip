  using System.Collections.ObjectModel;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^^^^^ reference scip-dotnet nuget . . Collections/
//                         ^^^^^^^^^^^ reference scip-dotnet nuget . . ObjectModel/
  using System.Windows.Input;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
//                     ^^^^^ reference scip-dotnet nuget . . Input/

  namespace AvaloniaApp.ViewModels;
//          ^^^^^^^^^^^ reference scip-dotnet nuget . . AvaloniaApp/
//                      ^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/

  public sealed class MainWindowViewModel
//                    ^^^^^^^^^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainWindowViewModel#
//                                        documentation ```cs\nclass MainWindowViewModel\n```
  {
      public string Title { get; } = "Avalonia fixture";
//                  ^^^^^ definition scip-dotnet nuget . . ViewModels/MainWindowViewModel#Title.
//                        documentation ```cs\npublic string MainWindowViewModel.Title { get; }\n```

      public string Greeting { get; } = "Welcome to Avalonia!";
//                  ^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainWindowViewModel#Greeting.
//                           documentation ```cs\npublic string MainWindowViewModel.Greeting { get; }\n```

      public bool IsBusy { get; set; }
//                ^^^^^^ definition scip-dotnet nuget . . ViewModels/MainWindowViewModel#IsBusy.
//                       documentation ```cs\npublic bool MainWindowViewModel.IsBusy { get; set; }\n```

      public ObservableCollection<PersonViewModel> People { get; } = [];
//                                ^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/PersonViewModel#
//                                                 ^^^^^^ definition scip-dotnet nuget . . ViewModels/MainWindowViewModel#People.
//                                                        documentation ```cs\npublic ObservableCollection<PersonViewModel> MainWindowViewModel.People { get; }\n```

      public ICommand? SaveCommand { get; set; }
//           ^^^^^^^^ reference scip-dotnet nuget System.ObjectModel 11.0.0.0 Input/ICommand#
//                     ^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/MainWindowViewModel#SaveCommand.
//                                 documentation ```cs\npublic ICommand? MainWindowViewModel.SaveCommand { get; set; }\n```
  }

  public sealed class PersonViewModel
//                    ^^^^^^^^^^^^^^^ definition scip-dotnet nuget . . ViewModels/PersonViewModel#
//                                    documentation ```cs\nclass PersonViewModel\n```
  {
      public string FullName { get; set; } = "";
//                  ^^^^^^^^ definition scip-dotnet nuget . . ViewModels/PersonViewModel#FullName.
//                           documentation ```cs\npublic string PersonViewModel.FullName { get; set; }\n```
  }
