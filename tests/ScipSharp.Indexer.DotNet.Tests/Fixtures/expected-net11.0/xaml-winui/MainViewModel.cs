  using System.Collections.ObjectModel;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^^^^^ reference scip-dotnet nuget . . Collections/
//                         ^^^^^^^^^^^ reference scip-dotnet nuget . . ObjectModel/
  using WinUIApp.Models;
//      ^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/
//               ^^^^^^ reference scip-dotnet nuget . . Models/

  namespace WinUIApp;
//          ^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/

  public sealed class MainViewModel
//                    ^^^^^^^^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainViewModel#
//                                  documentation ```cs\nclass MainViewModel\n```
  {
      public string Title { get; set; } = "Contacts";
//                  ^^^^^ definition scip-dotnet nuget . . WinUIApp/MainViewModel#Title.
//                        documentation ```cs\npublic string MainViewModel.Title { get; set; }\n```

      public string Status { get; set; } = "";
//                  ^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainViewModel#Status.
//                         documentation ```cs\npublic string MainViewModel.Status { get; set; }\n```

      public ObservableCollection<Contact> Contacts { get; } = [];
//                                ^^^^^^^ reference scip-dotnet nuget . . Models/Contact#
//                                         ^^^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainViewModel#Contacts.
//                                                  documentation ```cs\npublic ObservableCollection<Contact> MainViewModel.Contacts { get; }\n```

      public bool CanAdd(string text) => text.Length > 0;
//                ^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainViewModel#CanAdd().
//                       documentation ```cs\npublic bool MainViewModel.CanAdd(string text)\n```
//                              ^^^^ definition scip-dotnet nuget . . WinUIApp/MainViewModel#CanAdd().(text)
//                                   documentation ```cs\nstring text\n```
//                                       ^^^^ reference scip-dotnet nuget . . WinUIApp/MainViewModel#CanAdd().(text)
//                                            ^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/String#Length.
  }

  public sealed class StatusControl
//                    ^^^^^^^^^^^^^ definition scip-dotnet nuget . . WinUIApp/StatusControl#
//                                  documentation ```cs\nclass StatusControl\n```
  {
      public string Message { get; set; } = "";
//                  ^^^^^^^ definition scip-dotnet nuget . . WinUIApp/StatusControl#Message.
//                          documentation ```cs\npublic string StatusControl.Message { get; set; }\n```
  }
