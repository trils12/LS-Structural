using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HtStructural.Addin.Features.Setup.CommandPalette;

using Geometry = System.Windows.Media.Geometry;

public class CommandPaletteConfigWindow : Window
{
	private readonly List<CommandPaletteItem> AkyLygbfpib;

	private TextBlock QZPLyaFG7rw;

	private readonly Dictionary<CommandPaletteItem, FrameworkElement> YvRLyKKwtk0 = new Dictionary<CommandPaletteItem, FrameworkElement>();

	private readonly List<Tuple<TextBlock, UniformGrid, Rectangle>> lN0LyErk1pv = new List<Tuple<TextBlock, UniformGrid, Rectangle>>();

	private static object TNsQbCwuMj3FCEQNF7NY;

	public CommandPaletteConfigWindow()
	{
		AkyLygbfpib = CommandPaletteRegistry.jwRLym2Pqkg();
		Title = "Configure Palette";
		Width = 340.0;
		MaxHeight = 560.0;
		ResizeMode = ResizeMode.NoResize;
		SizeToContent = SizeToContent.Height;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		Background = Brushes.Transparent;
		Content = VwdLyfPxZjd();
	}

	private UIElement VwdLyfPxZjd()
	{
		Border border = new Border
		{
			Background = Hex("#1E1E2E"),
			BorderBrush = Hex("#45475A"),
			BorderThickness = new Thickness(0.5),
			CornerRadius = new CornerRadius(10.0)
		};
		DockPanel dockPanel = new DockPanel();
		UIElement element = JeGLyIU0CxK();
		dockPanel.Children.Add(element);
		DockPanel.SetDock(element, Dock.Top);
		UIElement element2 = NV2Lyyh5Xin();
		dockPanel.Children.Add(element2);
		DockPanel.SetDock(element2, Dock.Top);
		UIElement element3 = AgsLy5mw6oQ();
		dockPanel.Children.Add(element3);
		DockPanel.SetDock(element3, Dock.Bottom);
		ScrollViewer scrollViewer = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
		};
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(10.0, 6.0, 10.0, 6.0)
		};
		EkvLyWWGVen(stackPanel);
		scrollViewer.Content = stackPanel;
		dockPanel.Children.Add(scrollViewer);
		border.Child = dockPanel;
		return border;
	}

	private UIElement JeGLyIU0CxK()
	{
		Border border = new Border
		{
			Background = Hex("#181825"),
			Padding = new Thickness(12.0, 8.0, 12.0, 8.0)
		};
		DockPanel dockPanel = new DockPanel
		{
			Children = { (UIElement)new TextBlock
			{
				Text = "Configure Palette",
				Foreground = Hex("#CBA6F7"),
				FontSize = 12.0,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = VerticalAlignment.Center
			} }
		};
		TextBlock element = new TextBlock
		{
			Text = "click để bật / tắt",
			Foreground = Hex("#585B70"),
			FontSize = 10.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		DockPanel.SetDock(element, Dock.Right);
		dockPanel.Children.Add(element);
		border.Child = dockPanel;
		return border;
	}

	private UIElement NV2Lyyh5Xin()
	{
		Border border = new Border
		{
			Background = Hex("#313244"),
			CornerRadius = new CornerRadius(4.0),
			Margin = new Thickness(10.0, 8.0, 10.0, 2.0)
		};
		TextBox UFLPvtw17KD = new TextBox
		{
			Background = Brushes.Transparent,
			Foreground = Hex("#CDD6F4"),
			BorderThickness = new Thickness(0.0),
			Padding = new Thickness(6.0, 4.0, 6.0, 4.0)
		};
		UFLPvtw17KD.TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			kqbLySUFLcI(UFLPvtw17KD.Text);
		};
		border.Child = UFLPvtw17KD;
		return border;
	}

	private void kqbLySUFLcI(string string_0)
	{
		bool flag = string.IsNullOrWhiteSpace(string_0);
		foreach (Tuple<TextBlock, UniformGrid, Rectangle> item4 in lN0LyErk1pv)
		{
			TextBlock item = item4.Item1;
			UniformGrid item2 = item4.Item2;
			Rectangle item3 = item4.Item3;
			bool flag2 = false;
			foreach (UIElement child in item2.Children)
			{
				if (child is FrameworkElement { DataContext: CommandPaletteItem dataContext } frameworkElement)
				{
					bool flag3 = flag || dataContext.DisplayName.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0 || dataContext.CommandName.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0;
					frameworkElement.Visibility = ((!flag3) ? Visibility.Collapsed : Visibility.Visible);
					if (flag3)
					{
						flag2 = true;
					}
				}
			}
			item.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
			item2.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
			if (item3 != null)
			{
				item3.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
			}
		}
	}

	private void EkvLyWWGVen(StackPanel stackPanel_0)
	{
		List<IGrouping<string, CommandPaletteItem>> list = (from c in AkyLygbfpib
			group c by c.Group).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			IGrouping<string, CommandPaletteItem> grouping = list[num];
			TextBlock textBlock = new TextBlock
			{
				Text = grouping.Key.ToUpperInvariant(),
				Foreground = Hex("#89B4FA"),
				FontSize = 10.0,
				FontWeight = FontWeights.SemiBold,
				Margin = new Thickness(2.0, (num != 0) ? 10 : 4, 2.0, 4.0)
			};
			stackPanel_0.Children.Add(textBlock);
			UniformGrid uniformGrid = new UniformGrid
			{
				Columns = 3
			};
			foreach (CommandPaletteItem item in grouping)
			{
				FrameworkElement frameworkElement = (FrameworkElement)u3OLy89Whfy(item);
				frameworkElement.DataContext = item;
				YvRLyKKwtk0[item] = frameworkElement;
				uniformGrid.Children.Add(frameworkElement);
			}
			stackPanel_0.Children.Add(uniformGrid);
			Rectangle rectangle = null;
			if (num < list.Count - 1)
			{
				rectangle = new Rectangle
				{
					Height = 0.5,
					Fill = Hex("#252535"),
					Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
				};
				stackPanel_0.Children.Add(rectangle);
			}
			lN0LyErk1pv.Add(new Tuple<TextBlock, UniformGrid, Rectangle>(textBlock, uniformGrid, rectangle));
		}
	}

	private UIElement u3OLy89Whfy(CommandPaletteItem commandPaletteItem_0)
	{
		Border qAmPvAbNH64 = new Border
		{
			Width = 13.0,
			Height = 13.0,
			CornerRadius = new CornerRadius(7.0),
			Background = ((!commandPaletteItem_0.IsEnabled) ? Hex("#313244") : Hex("#CBA6F7")),
			BorderBrush = ((!commandPaletteItem_0.IsEnabled) ? Hex("#45475A") : Hex("#CBA6F7")),
			BorderThickness = new Thickness(1.0),
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, 2.0, 2.0, 0.0)
		};
		Path element = new Path
		{
			Data = (commandPaletteItem_0.HasSvg ? Geometry.Parse(commandPaletteItem_0.IconData) : null),
			Stroke = Hex(commandPaletteItem_0.GroupColor ?? "#CBA6F7"),
			StrokeThickness = 1.4,
			StrokeLineJoin = PenLineJoin.Round,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round,
			Fill = Brushes.Transparent,
			Width = 20.0,
			Height = 20.0,
			Stretch = Stretch.Uniform,
			HorizontalAlignment = HorizontalAlignment.Center,
			Visibility = ((!commandPaletteItem_0.HasSvg) ? Visibility.Collapsed : Visibility.Visible)
		};
		BitmapImage source = null;
		if (!commandPaletteItem_0.HasSvg && !string.IsNullOrEmpty(commandPaletteItem_0.IconImagePath))
		{
			try
			{
				source = new BitmapImage(new Uri(commandPaletteItem_0.IconImagePath, UriKind.RelativeOrAbsolute));
			}
			catch
			{
			}
		}
		Image element2 = new Image
		{
			Source = source,
			Width = 20.0,
			Height = 20.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Visibility = (commandPaletteItem_0.HasSvg ? Visibility.Collapsed : Visibility.Visible)
		};
		TextBlock element3 = new TextBlock
		{
			Text = commandPaletteItem_0.DisplayName,
			Foreground = Hex("#CDD6F4"),
			FontSize = 9.5,
			TextAlignment = TextAlignment.Center,
			TextWrapping = TextWrapping.Wrap,
			MaxWidth = 60.0
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Vertical,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		if (!commandPaletteItem_0.HasSvg)
		{
			stackPanel.Children.Add(element2);
		}
		else
		{
			stackPanel.Children.Add(element);
		}
		stackPanel.Children.Add(new Border
		{
			Height = 3.0
		});
		stackPanel.Children.Add(element3);
		Border MK2PvY6ALwK = new Border
		{
			Background = Hex("#252535"),
			BorderBrush = Brushes.Transparent,
			BorderThickness = new Thickness(1.5),
			CornerRadius = new CornerRadius(6.0),
			Margin = new Thickness(2.0),
			Padding = new Thickness(4.0, 6.0, 4.0, 6.0),
			Cursor = Cursors.Hand
		};
		Path BkrPvkP8AqM = new Path
		{
			Data = Geometry.Parse("M12,17.27L18.18,21L16.54,13.97L22,9.24L14.81,8.62L12,2L9.19,8.62L2,9.24L7.45,13.97L5.82,21L12,17.27Z"),
			Fill = (commandPaletteItem_0.IsPriority ? Hex("#F9E2AF") : Hex("#585B70")),
			Stretch = Stretch.Uniform,
			Width = 12.0,
			Height = 12.0
		};
		Border border = new Border
		{
			Width = 16.0,
			Height = 16.0,
			Background = Brushes.Transparent,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(2.0, 2.0, 0.0, 0.0),
			Cursor = Cursors.Hand,
			ToolTip = "Hiển thị ưu tiên",
			Child = BkrPvkP8AqM
		};
		border.MouseLeftButtonUp += (object sender, MouseButtonEventArgs e) =>
		{
			e.Handled = true;
			commandPaletteItem_0.IsPriority = !commandPaletteItem_0.IsPriority;
			BkrPvkP8AqM.Fill = ((!commandPaletteItem_0.IsPriority) ? Hex("#585B70") : Hex("#F9E2AF"));
		};
		Grid grid = new Grid();
		grid.Children.Add(stackPanel);
		grid.Children.Add(qAmPvAbNH64);
		grid.Children.Add(border);
		MK2PvY6ALwK.Child = grid;
		MK2PvY6ALwK.MouseLeftButtonUp += (object sender, MouseButtonEventArgs e) =>
		{
			commandPaletteItem_0.IsEnabled = !commandPaletteItem_0.IsEnabled;
			qAmPvAbNH64.Background = (commandPaletteItem_0.IsEnabled ? Hex("#CBA6F7") : Hex("#313244"));
			qAmPvAbNH64.BorderBrush = (commandPaletteItem_0.IsEnabled ? Hex("#CBA6F7") : Hex("#45475A"));
			ujFLyunSTmV();
		};
		MK2PvY6ALwK.MouseEnter += (object sender, MouseEventArgs e) =>
		{
			MK2PvY6ALwK.Background = Hex("#2E2E40");
		};
		MK2PvY6ALwK.MouseLeave += (object sender, MouseEventArgs e) =>
		{
			MK2PvY6ALwK.Background = Hex("#252535");
		};
		return MK2PvY6ALwK;
	}

	private UIElement AgsLy5mw6oQ()
	{
		Border border = new Border
		{
			Background = Hex("#181825"),
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0)
		};
		DockPanel dockPanel = new DockPanel();
		QZPLyaFG7rw = new TextBlock
		{
			FontSize = 10.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		ujFLyunSTmV();
		dockPanel.Children.Add(QZPLyaFG7rw);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		DockPanel.SetDock(stackPanel, Dock.Right);
		Button button = pWPLy1jBujB("Cancel", "#313244", "#CDD6F4");
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			DialogResult = false;
			Close();
		};
		Button button2 = pWPLy1jBujB("OK", "#CBA6F7", "#1E1E2E", bool_0: true);
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			CommandPaletteRegistry.BDeLyTSIaBv(AkyLygbfpib);
			DialogResult = true;
			Close();
		};
		button2.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(button2);
		dockPanel.Children.Add(stackPanel);
		border.Child = dockPanel;
		return border;
	}

	private void ujFLyunSTmV()
	{
		if (QZPLyaFG7rw != null)
		{
			int num = Enumerable.Count(AkyLygbfpib, (CommandPaletteItem c) => c.IsEnabled);
			QZPLyaFG7rw.Inlines.Clear();
			QZPLyaFG7rw.Inlines.Add(new Run("Đang hiển thị ")
			{
				Foreground = Hex("#585B70")
			});
			QZPLyaFG7rw.Inlines.Add(new Run(num.ToString())
			{
				Foreground = Hex("#A6E3A1"),
				FontWeight = FontWeights.SemiBold
			});
			QZPLyaFG7rw.Inlines.Add(new Run(" lệnh")
			{
				Foreground = Hex("#585B70")
			});
		}
	}

	private static SolidColorBrush Hex(string h)
	{
		return new SolidColorBrush((Color)ColorConverter.ConvertFromString(h));
	}

	private static Button pWPLy1jBujB(object object_1, string string_0, string string_1, bool bool_0 = false)
	{
		return new Button
		{
			Content = object_1,
			Background = Hex(string_0),
			Foreground = Hex(string_1),
			BorderThickness = new Thickness(0.0),
			Padding = new Thickness(12.0, 5.0, 12.0, 5.0),
			FontSize = 11.0,
			FontWeight = ((!bool_0) ? FontWeights.Normal : FontWeights.SemiBold),
			Cursor = Cursors.Hand,
			Template = eiELy7YYUwb()
		};
	}

	private static ControlTemplate eiELy7YYUwb()
	{
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.SetBinding(Border.BackgroundProperty, new Binding("Background")
		{
			RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent)
		});
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(5.0));
		frameworkElementFactory.SetValue(Border.PaddingProperty, new Binding("Padding")
		{
			RelativeSource = new RelativeSource(RelativeSourceMode.TemplatedParent)
		});
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		controlTemplate.VisualTree = frameworkElementFactory;
		return controlTemplate;
	}

	[CompilerGenerated]
	private void kckLyOmC0qn(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	[CompilerGenerated]
	private void USnLyqMADeZ(object sender, RoutedEventArgs e)
	{
		CommandPaletteRegistry.BDeLyTSIaBv(AkyLygbfpib);
		DialogResult = true;
		Close();
	}

	internal static bool K0j4npwu9RaWXrhoD30p()
	{
		return TNsQbCwuMj3FCEQNF7NY == null;
	}
}
