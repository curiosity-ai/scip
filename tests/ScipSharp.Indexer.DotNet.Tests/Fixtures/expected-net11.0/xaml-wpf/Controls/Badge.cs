  using System.Windows;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
  using System.Windows.Controls;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/
//                     ^^^^^^^^ reference scip-dotnet nuget . . Controls/

  namespace WpfApp.Controls;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/
//                 ^^^^^^^^ reference scip-dotnet nuget . . Controls/

  public class Badge : Control
//             ^^^^^ definition scip-dotnet nuget . . Controls/Badge#
//                   documentation ```cs\nclass Badge\n```
//                   relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/Control#
//                   relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/FrameworkElement#
//                   relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Windows/UIElement#
//                   relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Media/Visual#
//                   relationship implementation scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyObject#
//                   relationship implementation scip-dotnet nuget WindowsBase 11.0.0.0 Threading/DispatcherObject#
//                   relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Animation/IAnimatable#
//                   relationship implementation scip-dotnet nuget System.ComponentModel.Primitives 11.0.0.0 ComponentModel/ISupportInitialize#
//                   relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/IFrameworkInputElement#
//                   relationship implementation scip-dotnet nuget PresentationCore 11.0.0.0 Windows/IInputElement#
//                   relationship implementation scip-dotnet nuget System.Xaml 11.0.0.0 Markup/IQueryAmbient#
//                     ^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Controls/Control#
  {
      public static readonly DependencyProperty TextProperty =
//                           ^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyProperty#
//                                              ^^^^^^^^^^^^ definition scip-dotnet nuget . . Controls/Badge#TextProperty.
//                                                           documentation ```cs\npublic static readonly DependencyProperty Badge.TextProperty\n```
          DependencyProperty.Register(nameof(Text), typeof(string), typeof(Badge));
//        ^^^^^^^^^^^^^^^^^^ reference scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyProperty#
//                           ^^^^^^^^ reference scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyProperty#Register().
//                                           ^^^^ reference scip-dotnet nuget . . Controls/Badge#Text.
//                                                                         ^^^^^ reference scip-dotnet nuget . . Controls/Badge#

      public string Text
//                  ^^^^ definition scip-dotnet nuget . . Controls/Badge#Text.
//                       documentation ```cs\npublic string Badge.Text { get; set; }\n```
      {
          get => (string)GetValue(TextProperty);
//                       ^^^^^^^^ reference scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyObject#GetValue().
//                                ^^^^^^^^^^^^ reference scip-dotnet nuget . . Controls/Badge#TextProperty.
          set => SetValue(TextProperty, value);
//               ^^^^^^^^ reference scip-dotnet nuget WindowsBase 11.0.0.0 Windows/DependencyObject#SetValue().
//                        ^^^^^^^^^^^^ reference scip-dotnet nuget . . Controls/Badge#TextProperty.
//                                      ^^^^^ reference scip-dotnet nuget . . Controls/Badge#set_Text().(value)
      }
  }
