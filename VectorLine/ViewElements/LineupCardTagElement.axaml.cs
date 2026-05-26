using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;

namespace VectorLine.ViewElements;

public partial class LineupCardTagElement : UserControl
{
    public static readonly DirectProperty<LineupCardTagElement, string> TagNameProperty = AvaloniaProperty.RegisterDirect<LineupCardTagElement, string>(nameof(TagName), o => o.TagName, (o, v) => o.TagName = v, defaultBindingMode: BindingMode.TwoWay);
    private string tagName;
    public string TagName
    {
        get { return this.tagName; }
        set
        {
            string oldValue = value;
            this.tagName = value;
            this.RaisePropertyChanged<string>(TagNameProperty, oldValue, value);
        }
    }

    public static readonly DirectProperty<LineupCardTagElement, SolidColorBrush> TagForegroundProperty = AvaloniaProperty.RegisterDirect<LineupCardTagElement, SolidColorBrush>(nameof(TagForeground), o => o.TagForeground, (o, v) => o.TagForeground = v, defaultBindingMode: BindingMode.TwoWay);
    private SolidColorBrush tagForeground;
    public SolidColorBrush TagForeground
    {
        get { return this.tagForeground; }
        set
        {
            SolidColorBrush oldValue = value;
            this.tagForeground = value;
            this.RaisePropertyChanged<SolidColorBrush>(TagForegroundProperty, oldValue, value);
        }
    }

    public LineupCardTagElement()
    {
        this.InitializeComponent();

        if (Design.IsDesignMode)
        {
            this.TagName = "Testtag";
            this.TagForeground = (SolidColorBrush)Brush.Parse("#6EE7B7");
        }
    }
}