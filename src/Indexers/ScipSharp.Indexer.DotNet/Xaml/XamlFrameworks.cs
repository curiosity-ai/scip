namespace ScipSharp.Indexer.DotNet.Xaml;

/// <summary>The XAML flavour a file is written in; it decides how the default framework namespace maps to CLR namespaces.</summary>
internal enum XamlDialect
{
    Wpf,
    WinUI,
    Uwp,
    Maui,
    Avalonia,
}

/// <summary>A CLR namespace of a UI framework, the assembly that defines it, and (for the fallback table) some of its types.</summary>
internal sealed record FrameworkNamespace(string Namespace, string Assembly, params string[] Types);

/// <summary>
/// Well-known XAML namespace URIs, and for each framework the CLR namespaces its default XAML namespace stands for.
/// With the framework's reference assemblies in the compilation the URI is resolved from their
/// <c>XmlnsDefinitionAttribute</c>s; the tables here serve WinUI/UWP (whose metadata has no such attributes) and the case
/// where the framework is not referenced at all (no SDK, no restore): a framework type then becomes a best-effort external
/// symbol in the namespace and assembly listed here (the first entry when the type is not listed).
/// </summary>
internal static class XamlFrameworks
{
    public const string Xaml2006 = "http://schemas.microsoft.com/winfx/2006/xaml";

    /// <summary>XAML 2009, the <c>x:</c> namespace of MAUI and Xamarin.Forms.</summary>
    public const string Xaml2009 = "http://schemas.microsoft.com/winfx/2009/xaml";

    /// <summary>The XAML language (<c>x:</c>) namespace, 2006 or 2009.</summary>
    public static bool IsXamlLanguage(string? uri) => uri is Xaml2006 or Xaml2009;
    public const string Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    public const string Maui = "http://schemas.microsoft.com/dotnet/2021/maui";
    public const string MauiGlobal = "http://schemas.microsoft.com/dotnet/maui/global";
    public const string XamarinForms = "http://xamarin.com/schemas/2014/forms";
    public const string Avalonia = "https://github.com/avaloniaui";
    public const string Blend = "http://schemas.microsoft.com/expression/blend/2008";
    public const string MarkupCompatibility = "http://schemas.openxmlformats.org/markup-compatibility/2006";
    public const string Xml = "http://www.w3.org/XML/1998/namespace";

    /// <summary>The framework namespace URIs this indexer knows a table for.</summary>
    public static bool IsFrameworkUri(string uri) => uri is Presentation or Maui or MauiGlobal or XamarinForms or Avalonia;

    private static readonly FrameworkNamespace[] WpfTable =
    [
        new("System.Windows.Controls", "PresentationFramework",
            "Button", "Grid", "StackPanel", "TextBox", "TextBlock", "Label", "ListBox", "ListBoxItem", "ComboBox", "ComboBoxItem",
            "CheckBox", "RadioButton", "Border", "DockPanel", "WrapPanel", "Canvas", "Image", "Menu", "MenuItem", "ContextMenu",
            "ScrollViewer", "TabControl", "TabItem", "UserControl", "Page", "Frame", "ContentControl", "ContentPresenter",
            "ItemsControl", "ItemsPresenter", "DataGrid", "DataGridTextColumn", "DataGridTemplateColumn", "ListView", "GridView",
            "GridViewColumn", "ProgressBar", "Slider", "Expander", "GroupBox", "ToolTip", "Viewbox", "ColumnDefinition",
            "RowDefinition", "ControlTemplate", "ItemsPanelTemplate", "PasswordBox", "RichTextBox", "TreeView", "TreeViewItem",
            "ToolBar", "ToolBarTray", "Separator", "GridSplitter", "VirtualizingStackPanel",
            "Control", "Panel", "Calendar", "DatePicker", "MediaElement", "InkCanvas", "DocumentViewer", "FlowDocumentScrollViewer",
            "AccessText", "Validation", "ToolTipService", "ContextMenuService", "SelectionMode", "Orientation", "Dock"),
        new("System.Windows", "PresentationFramework",
            "Window", "Application", "Style", "Setter", "EventSetter", "Trigger", "DataTrigger", "MultiTrigger", "MultiDataTrigger",
            "EventTrigger", "Condition", "ResourceDictionary", "DataTemplate", "HierarchicalDataTemplate", "FrameworkElement",
            "FrameworkContentElement", "Thickness", "CornerRadius", "GridLength", "VisualStateManager", "VisualState",
            "VisualStateGroup", "VisualTransition", "StaticResourceExtension", "DynamicResourceExtension", "TemplateBindingExtension",
            "ThemeDictionaryExtension", "ComponentResourceKey", "PropertyPath", "SystemColors", "SystemParameters", "FontWeights",
            "FontStyles", "FontStretches", "HorizontalAlignment", "VerticalAlignment", "TextWrapping", "ResizeMode", "WindowState",
            "WindowStyle", "SizeToContent", "WindowStartupLocation"),
        new("System.Windows", "PresentationCore", "UIElement", "ContentElement", "Visibility", "TextAlignment", "TextDecorations", "Duration", "Point", "Size", "Rect"),
        new("System.Windows.Data", "PresentationFramework",
            "Binding", "MultiBinding", "PriorityBinding", "RelativeSource", "CollectionViewSource", "ObjectDataProvider", "XmlDataProvider",
            "BindingMode", "UpdateSourceTrigger", "IValueConverter", "IMultiValueConverter"),
        new("System.Windows.Media", "PresentationCore",
            "SolidColorBrush", "LinearGradientBrush", "RadialGradientBrush", "GradientStop", "GradientStopCollection", "ImageBrush",
            "VisualBrush", "DrawingBrush", "Brush", "Brushes", "Color", "Colors", "FontFamily", "ScaleTransform", "RotateTransform",
            "TranslateTransform", "SkewTransform", "MatrixTransform", "TransformGroup", "Geometry", "PathGeometry", "PathFigure",
            "LineSegment", "BezierSegment", "ArcSegment", "RectangleGeometry", "EllipseGeometry", "GeometryGroup", "DrawingImage",
            "GeometryDrawing", "DrawingGroup", "Pen", "RenderOptions", "TextOptions"),
        new("System.Windows.Media.Effects", "PresentationCore", "DropShadowEffect", "BlurEffect"),
        new("System.Windows.Media.Imaging", "PresentationCore", "BitmapImage"),
        new("System.Windows.Media.Animation", "PresentationCore",
            "DoubleAnimation", "ColorAnimation", "ThicknessAnimation", "PointAnimation", "DoubleAnimationUsingKeyFrames",
            "ObjectAnimationUsingKeyFrames", "DiscreteObjectKeyFrame", "EasingDoubleKeyFrame", "LinearDoubleKeyFrame",
            "CubicEase", "QuadraticEase", "SineEase", "ElasticEase", "BounceEase"),
        new("System.Windows.Media.Animation", "PresentationFramework", "Storyboard", "BeginStoryboard", "StopStoryboard", "PauseStoryboard"),
        new("System.Windows.Shapes", "PresentationFramework", "Rectangle", "Ellipse", "Line", "Path", "Polygon", "Polyline", "Shape"),
        new("System.Windows.Documents", "PresentationFramework",
            "Run", "Paragraph", "Hyperlink", "Bold", "Italic", "Underline", "LineBreak", "Span", "FlowDocument", "Section", "List",
            "ListItem", "Table", "TableRow", "TableCell", "TableRowGroup", "TableColumn", "InlineUIContainer", "BlockUIContainer", "Figure", "Floater"),
        new("System.Windows.Input", "PresentationCore", "KeyBinding", "MouseBinding", "InputBinding", "CommandBinding", "KeyGesture", "Cursors", "Keyboard", "Mouse", "FocusManager", "ApplicationCommands"),
        new("System.Windows.Input", "PresentationFramework", "KeyboardNavigation"),
        new("System.Windows.Navigation", "PresentationFramework", "NavigationWindow", "JournalEntry"),
        new("System.Windows.Controls.Primitives", "PresentationFramework", "Popup", "ToggleButton", "RepeatButton", "Thumb", "Track", "ScrollBar", "UniformGrid", "ButtonBase", "Selector", "TextBoxBase", "RangeBase", "StatusBar", "StatusBarItem"),
    ];

    private static readonly FrameworkNamespace[] MauiTable =
    [
        new("Microsoft.Maui.Controls", "Microsoft.Maui.Controls"),
        new("Microsoft.Maui.Controls.Shapes", "Microsoft.Maui.Controls", "Rectangle", "RoundRectangle", "Ellipse", "Line", "Path", "Polygon", "Polyline"),
        new("Microsoft.Maui", "Microsoft.Maui", "Thickness", "CornerRadius", "Font", "TextAlignment", "LineBreakMode"),
        new("Microsoft.Maui.Graphics", "Microsoft.Maui.Graphics", "Color", "Colors"),
    ];

    private static readonly FrameworkNamespace[] XamarinFormsTable =
    [
        new("Xamarin.Forms", "Xamarin.Forms.Core"),
        new("Xamarin.Forms.Shapes", "Xamarin.Forms.Core", "Rectangle", "RoundRectangle", "Ellipse", "Line", "Path", "Polygon", "Polyline"),
    ];

    private static readonly FrameworkNamespace[] AvaloniaTable =
    [
        new("Avalonia.Controls", "Avalonia.Controls"),
        new("Avalonia.Controls", "Avalonia.Base", "ResourceDictionary", "Classes"),
        new("Avalonia.Styling", "Avalonia.Base", "Style", "Styles", "Setter", "ControlTheme"),
        new("Avalonia.Media", "Avalonia.Base",
            "SolidColorBrush", "LinearGradientBrush", "RadialGradientBrush", "GradientStop", "ImageBrush", "Brush", "Brushes",
            "Color", "Colors", "FontFamily", "FontWeight", "ScaleTransform", "RotateTransform", "TranslateTransform", "TransformGroup",
            "StreamGeometry", "PathGeometry", "DrawingImage", "GeometryDrawing", "DrawingGroup", "BoxShadows"),
        new("Avalonia.Controls.Shapes", "Avalonia.Controls", "Rectangle", "Ellipse", "Line", "Path", "Polygon", "Polyline", "Shape"),
        new("Avalonia.Controls.Primitives", "Avalonia.Controls", "TemplatedControl", "Popup", "ToggleButton", "RepeatButton", "UniformGrid", "ScrollBar", "Thumb", "Track"),
        new("Avalonia.Controls.Templates", "Avalonia.Controls", "FuncDataTemplate", "FuncControlTemplate"),
        new("Avalonia.Markup.Xaml.Templates", "Avalonia.Markup.Xaml", "DataTemplate", "ControlTemplate", "ItemsPanelTemplate", "TreeDataTemplate", "Template"),
        new("Avalonia.Markup.Xaml.Styling", "Avalonia.Markup.Xaml", "StyleInclude", "ResourceInclude", "MergeResourceInclude"),
        new("Avalonia.Markup.Xaml.MarkupExtensions", "Avalonia.Markup.Xaml", "StaticResourceExtension", "DynamicResourceExtension", "CompiledBindingExtension", "ReflectionBindingExtension"),
        new("Avalonia.Data", "Avalonia.Markup", "Binding", "MultiBinding", "RelativeSource", "TemplateBinding"),
        new("Avalonia.Layout", "Avalonia.Base", "HorizontalAlignment", "VerticalAlignment", "Orientation", "Layoutable"),
        new("Avalonia.Animation", "Avalonia.Base", "Animation", "KeyFrame", "Transitions", "DoubleTransition", "BrushTransition"),
        new("Avalonia.Themes.Fluent", "Avalonia.Themes.Fluent", "FluentTheme"),
        new("Avalonia.Themes.Simple", "Avalonia.Themes.Simple", "SimpleTheme"),
        new("Avalonia.Controls", "Avalonia.Base", "Design"),
    ];

    private static FrameworkNamespace[] UiXamlTable(string root, string assembly) =>
    [
        new($"{root}.Controls", assembly),
        new(root, assembly,
            "Application", "Window", "Style", "Setter", "ResourceDictionary", "DataTemplate", "FrameworkElement", "UIElement",
            "Thickness", "CornerRadius", "GridLength", "VisualStateManager", "VisualState", "VisualStateGroup", "VisualTransition",
            "StateTrigger", "AdaptiveTrigger", "PropertyPath", "Visibility", "HorizontalAlignment", "VerticalAlignment", "TextAlignment",
            "TextWrapping", "DependencyObject", "Duration"),
        new($"{root}.Media", assembly,
            "SolidColorBrush", "LinearGradientBrush", "GradientStop", "ImageBrush", "Brush", "FontFamily", "ScaleTransform",
            "RotateTransform", "TranslateTransform", "CompositeTransform", "TransformGroup", "AcrylicBrush", "MicaBackdrop", "ThemeShadow"),
        new($"{root}.Media.Animation", assembly, "Storyboard", "DoubleAnimation", "ColorAnimation", "EntranceThemeTransition", "TransitionCollection", "NavigationThemeTransition"),
        new($"{root}.Shapes", assembly, "Rectangle", "Ellipse", "Line", "Path", "Polygon", "Polyline"),
        new($"{root}.Documents", assembly, "Run", "Paragraph", "Hyperlink", "Bold", "Italic", "Underline", "LineBreak", "Span"),
        new($"{root}.Data", assembly, "Binding", "RelativeSource", "CollectionViewSource", "IValueConverter"),
        new($"{root}.Controls.Primitives", assembly, "Popup", "ToggleButton", "RepeatButton", "FlyoutBase", "ButtonBase", "Selector", "RangeBase"),
    ];

    private static readonly FrameworkNamespace[] WinUITable = UiXamlTable("Microsoft.UI.Xaml", "Microsoft.WinUI");
    private static readonly FrameworkNamespace[] UwpTable = UiXamlTable("Windows.UI.Xaml", "Windows");

    /// <summary>The CLR namespaces (with their assemblies) a framework URI stands for in <paramref name="dialect"/>.</summary>
    public static FrameworkNamespace[] Table(string uri, XamlDialect dialect) => uri switch
    {
        Maui or MauiGlobal => MauiTable,
        XamarinForms => XamarinFormsTable,
        Avalonia => AvaloniaTable,
        Presentation => dialect switch
        {
            XamlDialect.WinUI => WinUITable,
            XamlDialect.Uwp => UwpTable,
            _ => WpfTable,
        },
        _ => [],
    };

    /// <summary>The namespace and assembly a framework type most likely lives in, for a best-effort external symbol.</summary>
    public static FrameworkNamespace? Guess(string uri, XamlDialect dialect, string typeName)
    {
        var table = Table(uri, dialect);
        if (table.Length == 0)
        {
            return null;
        }

        foreach (var entry in table)
        {
            if (Array.IndexOf(entry.Types, typeName) >= 0)
            {
                return entry;
            }
        }

        return table[0];
    }
}
