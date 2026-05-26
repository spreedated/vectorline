using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using static Enumerations;

namespace VectorLine.ViewElements;

public partial class LineupCard : UserControl
{
    public static readonly DirectProperty<LineupCard, Bitmap> ThumbnailProperty = AvaloniaProperty.RegisterDirect<LineupCard, Bitmap>(nameof(Thumbnail), o => o.Thumbnail, (o, v) => o.Thumbnail = v, defaultBindingMode: BindingMode.TwoWay);
    private Bitmap thumbnail;
    public Bitmap Thumbnail
    {
        get { return this.thumbnail; }
        set
        {
            Bitmap oldValue = value;
            this.thumbnail = value;
            this.RaisePropertyChanged<Bitmap>(ThumbnailProperty, oldValue, value);
        }
    }

    public static readonly DirectProperty<LineupCard, string> TitleProperty = AvaloniaProperty.RegisterDirect<LineupCard, string>(nameof(Title), o => o.Title, (o, v) => o.Title = v, defaultBindingMode: BindingMode.TwoWay);
    private string title;
    public string Title
    {
        get { return this.title; }
        set
        {
            string oldValue = value;
            this.title = value;
            this.RaisePropertyChanged<string>(TitleProperty, oldValue, value);
        }
    }

    public static readonly DirectProperty<LineupCard, string> DescriptionProperty = AvaloniaProperty.RegisterDirect<LineupCard, string>(nameof(Description), o => o.Description, (o, v) => o.Description = v, defaultBindingMode: BindingMode.TwoWay);
    private string description;
    public string Description
    {
        get { return this.description; }
        set
        {
            string oldValue = value;
            this.description = value;
            this.RaisePropertyChanged<string>(DescriptionProperty, oldValue, value);
        }
    }

    public static readonly DirectProperty<LineupCard, string[]> TagsProperty = AvaloniaProperty.RegisterDirect<LineupCard, string[]>(nameof(Tags), o => o.Tags, (o, v) => o.Tags = v, defaultBindingMode: BindingMode.TwoWay);
    private string[] tags;
    public string[] Tags
    {
        get { return this.tags; }
        set
        {
            string[] oldValue = value;
            this.tags = value;
            this.RaisePropertyChanged<string[]>(TagsProperty, oldValue, value);
            this.CreateTagPanel();
        }
    }

    public static readonly DirectProperty<LineupCard, Techniques> TechniqueProperty = AvaloniaProperty.RegisterDirect<LineupCard, Techniques>(nameof(Technique), o => o.Technique, (o, v) => o.Technique = v, defaultBindingMode: BindingMode.TwoWay);
    private Techniques technique;
    public Techniques Technique
    {
        get { return this.technique; }
        set
        {
            Techniques oldValue = value;
            this.technique = value;
            this.RaisePropertyChanged<Techniques>(TechniqueProperty, oldValue, value);
            this.CreateTagPanel();
        }
    }

    public LineupCard()
    {
        this.InitializeComponent();
        
        if (Design.IsDesignMode)
        {
            this.Title = "Test title";
            this.Description = "Test description";
            this.Technique = Techniques.Runjumpthrow;
            this.Tags = ["tag1", "tag2", "tag3"];
        }
    }

    private void CreateTagPanel()
    {
        this.TagsPanel.Children.Clear();

        if (this.Technique != default)
        {
            LineupCardTagElement e = new()
            {
                TagName = this.Technique.ToString(),
                TagForeground = new SolidColorBrush(Color.Parse("#6EE7B7"))
            };
            this.TagsPanel.Children.Add(e);
        }

        if (this.Tags != null)
        {
            foreach (string tag in this.Tags)
            {
                LineupCardTagElement e = new()
                {
                    TagName = tag,
                    TagForeground = new SolidColorBrush(Color.Parse("#FFFFFF"))
                };
                this.TagsPanel.Children.Add(e);
            }
        }
    }
}