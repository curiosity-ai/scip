  using System.Windows.Controls;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/

  namespace WpfApp.Controls;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/
//                 ^^^^^^^^ reference scip-dotnet nuget . . Controls/

  public partial class SearchBox : UserControl
//                     ^^^^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#
//                               documentation ```cs\nclass SearchBox\n```
//                               relationship implementation scip-dotnet nuget . . UserControl#
  {
      public SearchBox() => InitializeComponent();
//           ^^^^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#`.ctor`().
//                     documentation ```cs\npublic SearchBox.SearchBox()\n```
//                          ^^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget . . Controls/SearchBox#InitializeComponent().

      public void Clear() => queryBox.Clear();
//                ^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#Clear().
//                      documentation ```cs\npublic void SearchBox.Clear()\n```
//                           ^^^^^^^^ reference scip-dotnet nuget . . Controls/SearchBox#queryBox.

      private void OnQueryChanged(object sender, TextChangedEventArgs e)
//                 ^^^^^^^^^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#OnQueryChanged().
//                                documentation ```cs\nprivate void SearchBox.OnQueryChanged(object sender, TextChangedEventArgs e)\n```
//                                       ^^^^^^ definition scip-dotnet nuget . . Controls/SearchBox#OnQueryChanged().(sender)
//                                              documentation ```cs\nobject sender\n```
//                                                                    ^ definition scip-dotnet nuget . . Controls/SearchBox#OnQueryChanged().(e)
//                                                                      documentation ```cs\nTextChangedEventArgs e\n```
      {
      }
  }
