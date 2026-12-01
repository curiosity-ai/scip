  using System.Windows.Controls;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
//                     ^^^^^^^^ reference scip-dotnet nuget . . Controls/

  namespace WpfApp.Controls;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/
//                 ^^^^^^^^ reference scip-dotnet nuget . . Controls/

  public partial class SearchBox : UserControl
//                     ^^^^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#
//                               documentation ```cs\nclass SearchBox\n```
//                               documentation <member name="T:WpfApp.Controls.SearchBox">\n    <summary>\n    SearchBox\n    </summary>\n</member>\n
//                               relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/UserControl#
//                               relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/ContentControl#
//                               relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/Control#
//                               relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/FrameworkElement#
//                               relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Windows/UIElement#
//                               relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Media/Visual#
//                               relationship implementation scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyObject#
//                               relationship implementation scip-dotnet nuget WindowsBase 11.0.0.0 Threading/DispatcherObject#
//                               relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Animation/IAnimatable#
//                               relationship implementation scip-dotnet nuget System.ComponentModel.Primitives 11.0.0.0 ComponentModel/ISupportInitialize#
//                               relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/IFrameworkInputElement#
//                               relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Windows/IInputElement#
//                               relationship implementation scip-dotnet nuget System.Xaml 11.0.0.0 Markup/IQueryAmbient#
//                               relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Markup/IAddChild#
//                               relationship implementation scip-dotnet nuget System.Xaml 11.0.0.0 Markup/IComponentConnector#
//                                 ^^^^^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/UserControl#
  {
      public SearchBox() => InitializeComponent();
//           ^^^^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#`.ctor`().
//                     documentation ```cs\npublic SearchBox.SearchBox()\n```
//                          ^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Controls/SearchBox#InitializeComponent().

      public void Clear() => queryBox.Clear();
//                ^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#Clear().
//                      documentation ```cs\npublic void SearchBox.Clear()\n```
//                           ^^^^^^^^ reference scip-dotnet nuget . . Controls/SearchBox#queryBox.
//                                    ^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/TextBox#Clear().

      private void OnQueryChanged(object sender, TextChangedEventArgs e)
//                 ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#OnQueryChanged().
//                                documentation ```cs\nprivate void SearchBox.OnQueryChanged(object sender, TextChangedEventArgs e)\n```
//                                       ^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#OnQueryChanged().(sender)
//                                              documentation ```cs\nobject sender\n```
//                                               ^^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/TextChangedEventArgs#
//                                                                    ^ definition scip-dotnet nuget . . Controls/SearchBox#OnQueryChanged().(e)
//                                                                      documentation ```cs\nTextChangedEventArgs e\n```
      {
      }
  }
