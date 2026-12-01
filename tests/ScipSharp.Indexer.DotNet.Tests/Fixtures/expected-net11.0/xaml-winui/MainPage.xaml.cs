  namespace WinUIApp;
//          ^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/

  public sealed partial class MainPage
//                            ^^^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainPage#
//                                     documentation ```cs\nclass MainPage\n```
  {
      public MainPage()
//           ^^^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainPage#`.ctor`().
//                    documentation ```cs\npublic MainPage.MainPage()\n```
      {
          InitializeComponent();
//        ^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/MainPage#InitializeComponent().
      }

      public MainViewModel ViewModel { get; } = new();
//           ^^^^^^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/MainViewModel#
//                         ^^^^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainPage#ViewModel.
//                                   documentation ```cs\npublic MainViewModel MainPage.ViewModel { get; }\n```

      private void OnAddClick(object sender, EventArgs e)
//                 ^^^^^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainPage#OnAddClick().
//                            documentation ```cs\nprivate void MainPage.OnAddClick(object sender, EventArgs e)\n```
//                                   ^^^^^^ definition scip-dotnet nuget . . WinUIApp/MainPage#OnAddClick().(sender)
//                                          documentation ```cs\nobject sender\n```
//                                           ^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/EventArgs#
//                                                     ^ definition scip-dotnet nuget . . WinUIApp/MainPage#OnAddClick().(e)
//                                                       documentation ```cs\nEventArgs e\n```
      {
          ViewModel.Contacts.Add(new Models.Contact { Name = ViewModel.Title });
//        ^^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/MainPage#ViewModel.
//                  ^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/MainViewModel#Contacts.
//                           ^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 ObjectModel/Collection#Add().
//                                   ^^^^^^ reference scip-dotnet nuget . . Models/
//                                          ^^^^^^^ reference scip-dotnet nuget . . Models/Contact#
//                                                    ^^^^ reference scip-dotnet nuget . . Models/Contact#Name.
//                                                           ^^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/MainPage#ViewModel.
//                                                                     ^^^^^ reference scip-dotnet nuget . . WinUIApp/MainViewModel#Title.
          addButton.IsEnabled = titleText.Text.Length > 0;
//        ^^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/MainPage#addButton.
//                              ^^^^^^^^^ reference scip-dotnet nuget . . WinUIApp/MainPage#titleText.
      }
  }
