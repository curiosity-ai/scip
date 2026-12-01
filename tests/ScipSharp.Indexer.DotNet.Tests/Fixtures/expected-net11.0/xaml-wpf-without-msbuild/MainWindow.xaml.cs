  using System.Windows;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
  using System.Windows.Controls;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/

  namespace WpfApp;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/

  public partial class MainWindow : Window
//                     ^^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#
//                                documentation ```cs\nclass MainWindow\n```
//                                relationship implementation scip-dotnet nuget . . Window#
  {
      public MainWindow()
//           ^^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#`.ctor`().
//                      documentation ```cs\npublic MainWindow.MainWindow()\n```
      {
          InitializeComponent();
//        ^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#InitializeComponent().
          DataContext = new ViewModels.MainViewModel();
//                          ^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/
//                                     ^^^^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/MainViewModel#
          okButton.IsDefault = true;
//        ^^^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#okButton.
      }

      private void OnOkClick(object sender, RoutedEventArgs e) => itemsList.SelectedIndex = -1;
//                 ^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnOkClick().
//                           documentation ```cs\nprivate void MainWindow.OnOkClick(object sender, RoutedEventArgs e)\n```
//                                  ^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnOkClick().(sender)
//                                         documentation ```cs\nobject sender\n```
//                                                          ^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnOkClick().(e)
//                                                            documentation ```cs\nRoutedEventArgs e\n```
//                                                                ^^^^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#itemsList.

      private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => search.Clear();
//                 ^^^^^^^^^^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnSelectionChanged().
//                                    documentation ```cs\nprivate void MainWindow.OnSelectionChanged(object sender, SelectionChangedEventArgs e)\n```
//                                           ^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnSelectionChanged().(sender)
//                                                  documentation ```cs\nobject sender\n```
//                                                                             ^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnSelectionChanged().(e)
//                                                                               documentation ```cs\nSelectionChangedEventArgs e\n```
//                                                                                   ^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#search.
//                                                                                          ^^^^^ reference scip-dotnet nuget . . Controls/SearchBox#Clear().
  }
