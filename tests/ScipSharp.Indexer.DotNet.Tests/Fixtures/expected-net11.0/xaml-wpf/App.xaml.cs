  using System.Windows;
//      ^^^^^^ reference scip-dotnet nuget . . System/
//             ^^^^^^^ reference scip-dotnet nuget . . Windows/

  namespace WpfApp;
//          ^^^^^^ reference scip-dotnet nuget . . WpfApp/

  public partial class App : Application
//                     ^^^ definition scip-dotnet nuget . . WpfApp/App#
//                         documentation ```cs\nclass App\n```
//                         documentation <member name="T:WpfApp.App">\n    <summary>\n    App\n    </summary>\n</member>\n
//                         relationship implementation scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/Application#
//                         relationship implementation scip-dotnet nuget WindowsBase 11.0.0.0 Threading/DispatcherObject#
//                         relationship implementation scip-dotnet nuget System.Xaml 11.0.0.0 Markup/IQueryAmbient#
//                           ^^^^^^^^^^^ reference scip-dotnet nuget PresentationFramework 11.0.0.0 Windows/Application#
  {
  }
