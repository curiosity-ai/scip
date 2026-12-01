  using System.Windows;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
  using System.Windows.Controls;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/

  namespace WpfApp.Controls;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/
//                 ^^^^^^^^ reference scip-dotnet nuget . . Controls/

  public class Badge : Control
//             ^^^^^ definition scip-dotnet nuget . . Controls/Badge#
//                   documentation ```cs\nclass Badge\n```
//                   relationship implementation scip-dotnet nuget . . Control#
  {
      public static readonly DependencyProperty TextProperty =
//                                              ^^^^^^^^^^^^ definition scip-dotnet nuget . . Controls/Badge#TextProperty.
//                                                           documentation ```cs\npublic static readonly DependencyProperty Badge.TextProperty\n```
          DependencyProperty.Register(nameof(Text), typeof(string), typeof(Badge));
//                                           ^^^^ reference scip-dotnet nuget . . Controls/Badge#Text.
//                                                                         ^^^^^ reference scip-dotnet nuget . . Controls/Badge#

      public string Text
//                  ^^^^ definition scip-dotnet nuget . . Controls/Badge#Text.
//                       documentation ```cs\npublic string Badge.Text { get; set; }\n```
      {
          get => (string)GetValue(TextProperty);
//                                ^^^^^^^^^^^^ reference scip-dotnet nuget . . Controls/Badge#TextProperty.
          set => SetValue(TextProperty, value);
//                        ^^^^^^^^^^^^ reference scip-dotnet nuget . . Controls/Badge#TextProperty.
//                                      ^^^^^ reference scip-dotnet nuget . . Controls/Badge#set_Text().(value)
      }
  }
