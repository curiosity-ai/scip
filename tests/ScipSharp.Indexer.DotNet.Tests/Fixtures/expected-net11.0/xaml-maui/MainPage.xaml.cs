  namespace MauiApp;
//          ^^^^^^^ reference scip-dotnet nuget . . MauiApp/

  public partial class MainPage
//                     ^^^^^^^^ definition scip-dotnet nuget . . MauiApp/MainPage#
//                              documentation ```cs\nclass MainPage\n```
  {
      private int _count;
//                ^^^^^^ definition scip-dotnet nuget . . MauiApp/MainPage#_count.
//                       documentation ```cs\nprivate int MainPage._count\n```

      public MainPage()
//           ^^^^^^^^ definition scip-dotnet nuget . . MauiApp/MainPage#`.ctor`().
//                    documentation ```cs\npublic MainPage.MainPage()\n```
      {
          InitializeComponent();
//        ^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . MauiApp/MainPage#InitializeComponent().
      }

      private void OnCounterClicked(object? sender, EventArgs e)
//                 ^^^^^^^^^^^^^^^^ definition scip-dotnet nuget . . MauiApp/MainPage#OnCounterClicked().
//                                  documentation ```cs\nprivate void MainPage.OnCounterClicked(object? sender, EventArgs e)\n```
//                                          ^^^^^^ definition scip-dotnet nuget . . MauiApp/MainPage#OnCounterClicked().(sender)
//                                                 documentation ```cs\nobject? sender\n```
//                                                  ^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/EventArgs#
//                                                            ^ definition scip-dotnet nuget . . MauiApp/MainPage#OnCounterClicked().(e)
//                                                              documentation ```cs\nEventArgs e\n```
      {
          _count++;
//        ^^^^^^ reference scip-dotnet nuget . . MauiApp/MainPage#_count.
          CounterBtn.Text = $"Clicked {_count} times";
//        ^^^^^^^^^^ reference scip-dotnet nuget . . MauiApp/MainPage#CounterBtn.
//                                     ^^^^^^ reference scip-dotnet nuget . . MauiApp/MainPage#_count.
      }
  }
