  using System.Windows;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
  using System.Windows.Controls;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
//                     ^^^^^^^^ reference scip-dotnet nuget . . Controls/

  namespace WpfApp;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/

  public partial class MainWindow : Window
//                     ^^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#
//                                documentation ```cs\nclass MainWindow\n```
//                                documentation <member name="T:WpfApp.MainWindow">\n    <summary>\n    MainWindow\n    </summary>\n</member>\n
//                                relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/Window#
//                                relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/ContentControl#
//                                relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/Control#
//                                relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/FrameworkElement#
//                                relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Windows/UIElement#
//                                relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Media/Visual#
//                                relationship implementation scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyObject#
//                                relationship implementation scip-dotnet nuget WindowsBase 11.0.0.0 Threading/DispatcherObject#
//                                relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Animation/IAnimatable#
//                                relationship implementation scip-dotnet nuget System.ComponentModel.Primitives 11.0.0.0 ComponentModel/ISupportInitialize#
//                                relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/IFrameworkInputElement#
//                                relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Windows/IInputElement#
//                                relationship implementation scip-dotnet nuget System.Xaml 11.0.0.0 Markup/IQueryAmbient#
//                                relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Markup/IAddChild#
//                                relationship implementation scip-dotnet nuget System.Xaml 11.0.0.0 Markup/IComponentConnector#
//                                  ^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/Window#
  {
      public MainWindow()
//           ^^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#`.ctor`().
//                      documentation ```cs\npublic MainWindow.MainWindow()\n```
      {
          InitializeComponent();
//        ^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#InitializeComponent().
          DataContext = new ViewModels.MainViewModel();
//        ^^^^^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/FrameworkElement#DataContext.
//                          ^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/
//                                     ^^^^^^^^^^^^^ reference scip-dotnet nuget . . ViewModels/MainViewModel#
          okButton.IsDefault = true;
//        ^^^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#okButton.
//                 ^^^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/Button#IsDefault.
      }

      private void OnOkClick(object sender, RoutedEventArgs e) => itemsList.SelectedIndex = -1;
//                 ^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnOkClick().
//                           documentation ```cs\nprivate void MainWindow.OnOkClick(object sender, RoutedEventArgs e)\n```
//                                  ^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnOkClick().(sender)
//                                         documentation ```cs\nobject sender\n```
//                                          ^^^^^^^^^^^^^^^ reference scip-dotnet nuget PresentationCore 11.0.0.0 Windows/RoutedEventArgs#
//                                                          ^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnOkClick().(e)
//                                                            documentation ```cs\nRoutedEventArgs e\n```
//                                                                ^^^^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#itemsList.
//                                                                          ^^^^^^^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Primitives/Selector#SelectedIndex.

      private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) => search.Clear();
//                 ^^^^^^^^^^^^^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnSelectionChanged().
//                                    documentation ```cs\nprivate void MainWindow.OnSelectionChanged(object sender, SelectionChangedEventArgs e)\n```
//                                           ^^^^^^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnSelectionChanged().(sender)
//                                                  documentation ```cs\nobject sender\n```
//                                                   ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/SelectionChangedEventArgs#
//                                                                             ^ definition scip-dotnet nuget . . WpfApp/MainWindow#OnSelectionChanged().(e)
//                                                                               documentation ```cs\nSelectionChangedEventArgs e\n```
//                                                                                   ^^^^^^ reference scip-dotnet nuget . . WpfApp/MainWindow#search.
//                                                                                          ^^^^^ reference scip-dotnet nuget . . Controls/SearchBox#Clear().
  }
