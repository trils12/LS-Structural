using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;

namespace HtStructural.Addin.UI.Controls;

public partial class StatusFooter : UserControl, IComponentConnector
{
	public static readonly DependencyProperty vw5xMs1KaV;

	public static readonly DependencyProperty gUgx96SEHj;

	public static readonly DependencyProperty eDExxpPEIK;

	private bool OuixmLs4RR;

	private static object mhIxXphyYyG1D4SmVfwF;

	public string StatusText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(vw5xMs1KaV);
		}
		set
		{
			((DependencyObject)this).SetValue(vw5xMs1KaV, (object)value);
		}
	}

	public StatusLevel StatusType
	{
		get
		{
			return (StatusLevel)((DependencyObject)this).GetValue(gUgx96SEHj);
		}
		set
		{
			((DependencyObject)this).SetValue(gUgx96SEHj, (object)value);
		}
	}

	public object FooterContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(eDExxpPEIK);
		}
		set
		{
			((DependencyObject)this).SetValue(eDExxpPEIK, value);
		}
	}

	public StatusFooter()
	{
		try
		{
			InitializeComponent();
		}
		catch
		{
			nRDxiIo1Vm();
		}
	}

	private void nRDxiIo1Vm()
	{
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		StatusDot = new Ellipse
		{
			Width = 8.0,
			Height = 8.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		StatusDot.SetResourceReference(Shape.FillProperty, "InfoBrush");
		StatusDot.SetBinding(FrameworkElement.ToolTipProperty, new Binding("StatusType")
		{
			Source = this
		});
		Grid.SetColumn(StatusDot, 0);
		grid.Children.Add(StatusDot);
		TextBlock textBlock = new TextBlock
		{
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		textBlock.SetResourceReference(TextBlock.FontSizeProperty, "FontSizeCaption");
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, "TextPrimaryBrush");
		textBlock.SetBinding(TextBlock.TextProperty, new Binding("StatusText")
		{
			Source = this
		});
		Grid.SetColumn(textBlock, 1);
		grid.Children.Add(textBlock);
		ContentPresenter contentPresenter = new ContentPresenter
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		contentPresenter.SetBinding(ContentPresenter.ContentProperty, new Binding("FooterContent")
		{
			Source = this
		});
		Grid.SetColumn(contentPresenter, 2);
		grid.Children.Add(contentPresenter);
		FooterBorder = new Border
		{
			BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0),
			Padding = new Thickness(12.0, 4.0, 12.0, 4.0),
			Child = grid
		};
		FooterBorder.SetResourceReference(Border.BorderBrushProperty, "BorderBrush");
		FooterBorder.SetResourceReference(Border.BackgroundProperty, "FooterBgBrush");
		Content = FooterBorder;
	}

	private static void r8Wxeg7UxX(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is StatusFooter statusFooter)
		{
			statusFooter.vKsxltxNLm();
		}
	}

	private void vKsxltxNLm()
	{
		if (StatusDot != null && TryFindResource(StatusType switch
		{
			StatusLevel.Error => (object)"ErrorBrush", 
			StatusLevel.Success => "SuccessBrush", 
			StatusLevel.Warning => "WarningBrush", 
			_ => "InfoBrush", 
		}) is SolidColorBrush fill)
		{
			StatusDot.Fill = fill;
		}
	}

	static StatusFooter()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		vw5xMs1KaV = DependencyProperty.Register("StatusText", typeof(string), typeof(StatusFooter), new PropertyMetadata((object)"San sang"));
		gUgx96SEHj = DependencyProperty.Register("StatusType", typeof(StatusLevel), typeof(StatusFooter), new PropertyMetadata((object)StatusLevel.Info, (PropertyChangedCallback)r8Wxeg7UxX));
		eDExxpPEIK = DependencyProperty.Register("FooterContent", typeof(object), typeof(StatusFooter), new PropertyMetadata((PropertyChangedCallback)null));
	}

	internal static bool N2MAMMhydKHVyIbP0cBx()
	{
		return mhIxXphyYyG1D4SmVfwF == null;
	}
}
