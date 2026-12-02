using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.AutoDimTagRebarDamMcd;

public class SupportFilterWindow : Window
{
	[CompilerGenerated]
	private ObservableCollection<SupportFilterItem> Q8tUqYNnJhp = new ObservableCollection<SupportFilterItem>();

	[CompilerGenerated]
	private bool F03UqdWy6db;

	private readonly UIDocument GZeUqp6UNwe;

	private readonly Document VhyUqtwFT97;

	private static object N4Ne8iwwL8QMKnqZOdFG;

	public ObservableCollection<SupportFilterItem> Supports
	{
		[CompilerGenerated]
		get
		{
			return Q8tUqYNnJhp;
		}
		[CompilerGenerated]
		set
		{
			Q8tUqYNnJhp = value;
		}
	}

	public bool UseFilteredSelection
	{
		[CompilerGenerated]
		get
		{
			return F03UqdWy6db;
		}
		[CompilerGenerated]
		private set
		{
			F03UqdWy6db = value;
		}
	}

	public SupportFilterWindow(List<SupportAnchorPoint> list_0, Document document_1, UIDocument uidocument_1 = null)
	{
		Title = "Lọc Gối - Loại bỏ gối nhận diện sai";
		Width = 600.0;
		Height = 500.0;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		ResizeMode = ResizeMode.CanResizeWithGrip;
		VhyUqtwFT97 = document_1;
		GZeUqp6UNwe = uidocument_1;
		foreach (SupportAnchorPoint a in list_0.Where((SupportAnchorPoint x) => x.IsSupport && x.zwYUqxkfXqh != null))
		{
			Element element = document_1.GetElement(a.zwYUqxkfXqh);
			if (element == null || Supports.Any((SupportFilterItem s) => s.AnchorPoint?.zwYUqxkfXqh != null && s.AnchorPoint.zwYUqxkfXqh.Equals(a.zwYUqxkfXqh)))
			{
				continue;
			}
			ObservableCollection<SupportFilterItem> supports = Supports;
			SupportFilterItem supportFilterItem2 = new SupportFilterItem
			{
				IsSelected = true,
				ElementId = a.zwYUqxkfXqh.ToString()
			};
			Category category = element.Category;
			object obj;
			if (category != null)
			{
				obj = category.Name;
				if (obj != null)
				{
					goto IL_00f1;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Unknown";
			goto IL_00f1;
			IL_00f1:
			supportFilterItem2.Category = (string)obj;
			supportFilterItem2.Name = element.Name ?? "";
			supportFilterItem2.PositionU = a.U;
			supportFilterItem2.AnchorPoint = a;
			supports.Add(supportFilterItem2);
		}
		List<SupportFilterItem> list = Supports.OrderBy((SupportFilterItem x) => x.PositionU).ToList();
		Supports.Clear();
		foreach (SupportFilterItem item in list)
		{
			Supports.Add(item);
		}
		FppUqa7NKo5();
	}

	private void FppUqa7NKo5()
	{
		System.Windows.Controls.Grid grid = new System.Windows.Controls.Grid
		{
			Margin = new Thickness(10.0)
		};
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		TextBlock element = new TextBlock
		{
			Text = "Bỏ check các gối không cần thiết (dầm giao, cột cấy...)",
			FontWeight = FontWeights.Bold,
			Margin = new Thickness(0.0, 0.0, 0.0, 5.0)
		};
		System.Windows.Controls.Grid.SetRow(element, 0);
		grid.Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = "\ud83d\udca1 Click vào hàng để highlight gối trong Revit",
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 100, 100)),
			FontStyle = FontStyles.Italic,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		System.Windows.Controls.Grid.SetRow(element2, 1);
		grid.Children.Add(element2);
		ListView listView = new ListView
		{
			ItemsSource = Supports,
			SelectionMode = SelectionMode.Single
		};
		listView.SelectionChanged += DxfUqK9Kvhj;
		GridView gridView = new GridView();
		GridViewColumn gridViewColumn = new GridViewColumn
		{
			Width = 40.0
		};
		gridViewColumn.CellTemplate = hCgUqEAX7n6();
		gridView.Columns.Add(gridViewColumn);
		gridView.Columns.Add(new GridViewColumn
		{
			Header = "ID",
			Width = 80.0,
			DisplayMemberBinding = new System.Windows.Data.Binding("ElementId")
		});
		gridView.Columns.Add(new GridViewColumn
		{
			Header = "Loại",
			Width = 120.0,
			DisplayMemberBinding = new System.Windows.Data.Binding("Category")
		});
		gridView.Columns.Add(new GridViewColumn
		{
			Header = "Tên",
			Width = 180.0,
			DisplayMemberBinding = new System.Windows.Data.Binding("Name")
		});
		gridView.Columns.Add(new GridViewColumn
		{
			Header = "Vị trí U",
			Width = 80.0,
			DisplayMemberBinding = new System.Windows.Data.Binding("PositionU")
			{
				StringFormat = "F2"
			}
		});
		listView.View = gridView;
		System.Windows.Controls.Grid.SetRow(listView, 2);
		grid.Children.Add(listView);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 10.0, 0.0, 10.0)
		};
		Button button = new Button
		{
			Content = Strings.Common_Msg_SelectAll,
			Width = 100.0,
			Margin = new Thickness(0.0, 0.0, 5.0, 0.0)
		};
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			foreach (SupportFilterItem support in Supports)
			{
				support.IsSelected = true;
			}
		};
		stackPanel.Children.Add(button);
		Button button2 = new Button
		{
			Content = Strings.Common_Msg_DeselectAll,
			Width = 100.0,
			Margin = new Thickness(0.0, 0.0, 5.0, 0.0)
		};
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			foreach (SupportFilterItem support2 in Supports)
			{
				support2.IsSelected = false;
			}
		};
		stackPanel.Children.Add(button2);
		System.Windows.Controls.Grid.SetRow(stackPanel, 3);
		grid.Children.Add(stackPanel);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		Button button3 = new Button
		{
			Content = "OK - Dùng gối đã chọn",
			Width = 150.0,
			Height = 30.0,
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
			FontWeight = FontWeights.Bold,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)),
			Foreground = Brushes.White
		};
		button3.Click += DIpUq4iOUST;
		stackPanel2.Children.Add(button3);
		Button button4 = new Button
		{
			Content = "Bỏ qua - Dùng tất cả",
			Width = 150.0,
			Height = 30.0
		};
		button4.Click += NeFUqol07sg;
		stackPanel2.Children.Add(button4);
		System.Windows.Controls.Grid.SetRow(stackPanel2, 4);
		grid.Children.Add(stackPanel2);
		Content = grid;
	}

	private void DxfUqK9Kvhj(object sender, SelectionChangedEventArgs e)
	{
		if (GZeUqp6UNwe == null)
		{
			return;
		}
		SupportFilterItem supportFilterItem2 = (sender as ListView)?.SelectedItem as SupportFilterItem;
		if (!(supportFilterItem2?.AnchorPoint?.zwYUqxkfXqh != null))
		{
			return;
		}
		try
		{
			List<ElementId> elementIds = new List<ElementId> { supportFilterItem2.AnchorPoint.zwYUqxkfXqh };
			GZeUqp6UNwe.Selection.SetElementIds(elementIds);
		}
		catch
		{
		}
	}

	private DataTemplate hCgUqEAX7n6()
	{
		DataTemplate dataTemplate = new DataTemplate();
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(CheckBox));
		frameworkElementFactory.SetBinding(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty, new System.Windows.Data.Binding("IsSelected")
		{
			Mode = BindingMode.TwoWay
		});
		dataTemplate.VisualTree = frameworkElementFactory;
		return dataTemplate;
	}

	private void DIpUq4iOUST(object sender, RoutedEventArgs e)
	{
		UseFilteredSelection = true;
		DialogResult = true;
		Close();
	}

	private void NeFUqol07sg(object sender, RoutedEventArgs e)
	{
		UseFilteredSelection = false;
		DialogResult = false;
		Close();
	}

	public HashSet<ElementId> h0qUqksELvg()
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (SupportFilterItem item in Supports.Where((SupportFilterItem x) => !x.IsSelected))
		{
			if (item.AnchorPoint?.zwYUqxkfXqh != null)
			{
				hashSet.Add(item.AnchorPoint.zwYUqxkfXqh);
			}
		}
		return hashSet;
	}

	[CompilerGenerated]
	private void uwqUqAtYKZa(object sender, RoutedEventArgs e)
	{
		foreach (SupportFilterItem support in Supports)
		{
			support.IsSelected = true;
		}
	}

	[CompilerGenerated]
	private void HxIUqF6bNGy(object sender, RoutedEventArgs e)
	{
		foreach (SupportFilterItem support in Supports)
		{
			support.IsSelected = false;
		}
	}

	internal static bool wgZOO0wwCorDbQxpFlfD()
	{
		return N4Ne8iwwL8QMKnqZOdFG == null;
	}
}
