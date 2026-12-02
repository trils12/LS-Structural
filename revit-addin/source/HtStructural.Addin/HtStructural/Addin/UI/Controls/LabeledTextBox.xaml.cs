using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;

namespace HtStructural.Addin.UI.Controls;

public partial class LabeledTextBox : UserControl, IComponentConnector
{
	public static readonly RoutedEvent DNb9Qp9dvk;

	public static readonly DependencyProperty mhs96P0Lwv;

	public static readonly DependencyProperty l4e9rnrVaM;

	public static readonly DependencyProperty K0y9XaRV19;

	public static readonly DependencyProperty Bmb90QqEm9;

	public static readonly DependencyProperty mps92N1tN3;

	private bool XFC9fBFhGJ;

	internal static object YAN7glhyg4aGgJiIQUnq;

	public string Label
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(mhs96P0Lwv);
		}
		set
		{
			((DependencyObject)this).SetValue(mhs96P0Lwv, (object)value);
		}
	}

	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(l4e9rnrVaM);
		}
		set
		{
			((DependencyObject)this).SetValue(l4e9rnrVaM, (object)value);
		}
	}

	public string Unit
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(K0y9XaRV19);
		}
		set
		{
			((DependencyObject)this).SetValue(K0y9XaRV19, (object)value);
		}
	}

	public GridLength LabelWidth
	{
		get
		{
			return (GridLength)((DependencyObject)this).GetValue(Bmb90QqEm9);
		}
		set
		{
			((DependencyObject)this).SetValue(Bmb90QqEm9, (object)value);
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(mps92N1tN3);
		}
		set
		{
			((DependencyObject)this).SetValue(mps92N1tN3, (object)value);
		}
	}

	public event RoutedEventHandler TextChanged
	{
		add
		{
			AddHandler(DNb9Qp9dvk, value);
		}
		remove
		{
			RemoveHandler(DNb9Qp9dvk, value);
		}
	}

	public LabeledTextBox()
	{
		try
		{
			InitializeComponent();
		}
		catch
		{
			agp9hTfHFR();
		}
	}

	private void agp9hTfHFR()
	{
		Grid grid = new Grid();
		ColumnDefinition columnDefinition = new ColumnDefinition();
		columnDefinition.SetBinding(ColumnDefinition.WidthProperty, new Binding("LabelWidth")
		{
			Source = this
		});
		grid.ColumnDefinitions.Add(columnDefinition);
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock textBlock = new TextBlock
		{
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis,
			Margin = new Thickness(0.0, 0.0, 6.0, 0.0)
		};
		textBlock.SetBinding(TextBlock.TextProperty, new Binding("Label")
		{
			Source = this
		});
		textBlock.SetBinding(TextBlock.ForegroundProperty, new Binding("Foreground")
		{
			Source = this
		});
		Grid.SetColumn(textBlock, 0);
		grid.Children.Add(textBlock);
		TextBox textBox = new TextBox
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		textBox.SetBinding(TextBox.TextProperty, new Binding("Text")
		{
			Source = this,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
		textBox.SetBinding(TextBoxBase.IsReadOnlyProperty, new Binding("IsReadOnly")
		{
			Source = this
		});
		textBox.TextChanged += RSR9waS5ap;
		Grid.SetColumn(textBox, 1);
		grid.Children.Add(textBox);
		TextBlock textBlock2 = new TextBlock
		{
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(4.0, 0.0, 0.0, 0.0)
		};
		textBlock2.SetBinding(TextBlock.TextProperty, new Binding("Unit")
		{
			Source = this
		});
		textBlock2.SetResourceReference(TextBlock.ForegroundProperty, "TextSecondaryBrush");
		textBlock2.SetResourceReference(TextBlock.FontSizeProperty, "FontSizeCaption");
		Grid.SetColumn(textBlock2, 2);
		grid.Children.Add(textBlock2);
		Content = grid;
	}

	private void RSR9waS5ap(object sender, TextChangedEventArgs e)
	{
		RaiseEvent(new RoutedEventArgs(DNb9Qp9dvk));
	}

	static LabeledTextBox()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		DNb9Qp9dvk = EventManager.RegisterRoutedEvent("TextChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(LabeledTextBox));
		mhs96P0Lwv = DependencyProperty.Register("Label", typeof(string), typeof(LabeledTextBox), new PropertyMetadata((object)"Label:"));
		l4e9rnrVaM = DependencyProperty.Register("Text", typeof(string), typeof(LabeledTextBox), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
		K0y9XaRV19 = DependencyProperty.Register("Unit", typeof(string), typeof(LabeledTextBox), new PropertyMetadata((PropertyChangedCallback)null));
		Bmb90QqEm9 = DependencyProperty.Register("LabelWidth", typeof(GridLength), typeof(LabeledTextBox), new PropertyMetadata((object)new GridLength(120.0)));
		mps92N1tN3 = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(LabeledTextBox), new PropertyMetadata((object)false));
	}

	internal static bool adOuLdhyaUToUjD1TSlF()
	{
		return YAN7glhyg4aGgJiIQUnq == null;
	}
}
