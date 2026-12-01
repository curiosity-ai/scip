# Fixture sources

| Fixture | Origin | Licence |
|---|---|---|
| `project-beside-solution`, `symbol-kinds`, `syntax`, `syntax-slnx` | Ported from the upstream `scip-dotnet` snapshot tests (`.reference/scip-dotnet`) | Apache-2.0 (upstream) |
| `xaml-wpf` | Written for this repository: a WPF app (window, user control, resource dictionary with styles and a control template, `d:DataContext` bindings, event handlers, `x:Name` fields used in code-behind) | Apache-2.0 (this repository) |
| `xaml-maui` | Written for this repository, shaped like the `dotnet new maui` template (App/MainPage, `Resources/Styles/Colors.xaml`/`Styles.xaml`), with `x:DataType` compiled bindings | Apache-2.0 (this repository) |
| `xaml-avalonia` | Written for this repository, shaped like the Avalonia MVVM template (`.axaml` views, `Design.DataContext`, `x:DataType` compiled bindings, style selectors, `avares://` resource include) | Apache-2.0 (this repository) |
| `xaml-winui` | Written for this repository: a WinUI 3 page with `{x:Bind}` (paths, functions, `x:DataType` data templates) and `using:` namespaces | Apache-2.0 (this repository) |

The XAML fixtures reference no UI framework package, so nothing needs restoring: under MSBuild only `xaml-wpf` compiles
against framework reference assemblies (the Windows desktop targeting pack, restored with `EnableWindowsTargeting`); in the
others, and in `xaml-wpf` without MSBuild (`expected-*/xaml-wpf-without-msbuild`), framework types are best-effort
external symbols.
