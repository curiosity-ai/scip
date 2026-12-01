  namespace AvaloniaApp.Views;
//          ^^^^^^^^^^^ reference scip-dotnet nuget . . AvaloniaApp/
//                      ^^^^^ reference scip-dotnet nuget . . Views/

  public partial class MainWindow
//                     ^^^^^^^^^^ definition scip-dotnet nuget . . Views/MainWindow#
//                                documentation ```cs\nclass MainWindow\n```
  {
      public MainWindow()
//           ^^^^^^^^^^ definition scip-dotnet nuget . . Views/MainWindow#`.ctor`().
//                      documentation ```cs\npublic MainWindow.MainWindow()\n```
      {
          InitializeComponent();
//        ^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Views/MainWindow#InitializeComponent().
      }

      private void OnSaveClick(object? sender, EventArgs e) => SaveButton.Focus();
//                 ^^^^^^^^^^^ definition scip-dotnet nuget . . Views/MainWindow#OnSaveClick().
//                             documentation ```cs\nprivate void MainWindow.OnSaveClick(object? sender, EventArgs e)\n```
//                                     ^^^^^^ definition scip-dotnet nuget . . Views/MainWindow#OnSaveClick().(sender)
//                                            documentation ```cs\nobject? sender\n```
//                                             ^^^^^^^^^ reference scip-dotnet nuget System.Runtime 11.0.0.0 System/EventArgs#
//                                                       ^ definition scip-dotnet nuget . . Views/MainWindow#OnSaveClick().(e)
//                                                         documentation ```cs\nEventArgs e\n```
//                                                             ^^^^^^^^^^ reference scip-dotnet nuget . . Views/MainWindow#SaveButton.

      public object? Selected => People.SelectedItem;
//                   ^^^^^^^^ definition scip-dotnet nuget . . Views/MainWindow#Selected.
//                            documentation ```cs\npublic object? MainWindow.Selected { get; }\n```
//                               ^^^^^^ reference scip-dotnet nuget . . Views/MainWindow#People.
  }
