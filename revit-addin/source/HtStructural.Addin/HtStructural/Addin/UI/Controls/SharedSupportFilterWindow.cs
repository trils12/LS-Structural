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

namespace HtStructural.Addin.UI.Controls;

public class SharedSupportFilterWindow : Window
{
	[CompilerGenerated]
	private ObservableCollection<SharedSupportFilterItem> ejQiSkcUjmW = new ObservableCollection<SharedSupportFilterItem>();

	[CompilerGenerated]
	private bool djiiSAmHRVy;

	private readonly UIDocument YpWiSFncIrI;

	private readonly Document XK6iSYprogs;

	internal static object g10b5MQHjlF8SRtwsDrU;

	public ObservableCollection<SharedSupportFilterItem> Supports
	{
		[CompilerGenerated]
		get
		{
			return ejQiSkcUjmW;
		}
		[CompilerGenerated]
		set
		{
			ejQiSkcUjmW = value;
		}
	}

	public bool UseFilteredSelection
	{
		[CompilerGenerated]
		get
		{
			return djiiSAmHRVy;
		}
		[CompilerGenerated]
		private set
		{
			djiiSAmHRVy = value;
		}
	}

	public SharedSupportFilterWindow(List<DimensionAnchorPoint> list_0, Document document_1, UIDocument uidocument_1 = null)
	{
		Title = "Lọc Gối - Loại bỏ gối nhận diện sai";
		Width = 600.0;
		Height = 500.0;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		ResizeMode = ResizeMode.CanResizeWithGrip;
		XK6iSYprogs = document_1;
		YpWiSFncIrI = uidocument_1;
		foreach (DimensionAnchorPoint a in list_0.Where((DimensionAnchorPoint x) => x.IsSupport && x.eE0iS9YmV1u != null))
		{
			Element element = document_1.GetElement(a.eE0iS9YmV1u);
			if (element == null || Supports.Any((SharedSupportFilterItem s) => s.AnchorPoint?.eE0iS9YmV1u != null && s.AnchorPoint.eE0iS9YmV1u.Equals(a.eE0iS9YmV1u)))
			{
				continue;
			}
			ObservableCollection<SharedSupportFilterItem> supports = Supports;
			SharedSupportFilterItem sharedSupportFilterItem2 = new SharedSupportFilterItem
			{
				IsSelected = true,
				ElementId = a.eE0iS9YmV1u.ToString()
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
			sharedSupportFilterItem2.Category = (string)obj;
			sharedSupportFilterItem2.Name = element.Name ?? "";
			sharedSupportFilterItem2.PositionU = a.U;
			sharedSupportFilterItem2.AnchorPoint = a;
			supports.Add(sharedSupportFilterItem2);
		}
		List<SharedSupportFilterItem> list = Supports.OrderBy((SharedSupportFilterItem x) => x.PositionU).ToList();
		Supports.Clear();
		foreach (SharedSupportFilterItem item in list)
		{
			Supports.Add(item);
		}
		SKyiSOknyqJ();
	}

	private void SKyiSOknyqJ()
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
		listView.SelectionChanged += SiWiSqw86c5;
		GridView gridView = new GridView();
		GridViewColumn gridViewColumn = new GridViewColumn
		{
			Width = 40.0
		};
		gridViewColumn.CellTemplate = nuTiSgTBQhU();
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
			foreach (SharedSupportFilterItem support in Supports)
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
			foreach (SharedSupportFilterItem support2 in Supports)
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
		button3.Click += y2viSaDpK0Q;
		stackPanel2.Children.Add(button3);
		Button button4 = new Button
		{
			Content = "Bỏ qua - Dùng tất cả",
			Width = 150.0,
			Height = 30.0
		};
		button4.Click += OI3iSKOiLfs;
		stackPanel2.Children.Add(button4);
		System.Windows.Controls.Grid.SetRow(stackPanel2, 4);
		grid.Children.Add(stackPanel2);
		Content = grid;
	}

	private void SiWiSqw86c5(object sender, SelectionChangedEventArgs e)
	{
		if (YpWiSFncIrI == null)
		{
			return;
		}
		SharedSupportFilterItem sharedSupportFilterItem2 = (sender as ListView)?.SelectedItem as SharedSupportFilterItem;
		if (!(sharedSupportFilterItem2?.AnchorPoint?.eE0iS9YmV1u != null))
		{
			return;
		}
		try
		{
			List<ElementId> elementIds = new List<ElementId> { sharedSupportFilterItem2.AnchorPoint.eE0iS9YmV1u };
			YpWiSFncIrI.Selection.SetElementIds(elementIds);
		}
		catch
		{
		}
	}

	private DataTemplate nuTiSgTBQhU()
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

	private void y2viSaDpK0Q(object sender, RoutedEventArgs e)
	{
		UseFilteredSelection = true;
		DialogResult = true;
		Close();
	}

	private void OI3iSKOiLfs(object sender, RoutedEventArgs e)
	{
		UseFilteredSelection = false;
		DialogResult = false;
		Close();
	}

	public HashSet<ElementId> gfoiSExFKfh()
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (SharedSupportFilterItem item in Supports.Where((SharedSupportFilterItem x) => !x.IsSelected))
		{
			if (item.AnchorPoint?.eE0iS9YmV1u != null)
			{
				hashSet.Add(item.AnchorPoint.eE0iS9YmV1u);
			}
		}
		return hashSet;
	}

	[CompilerGenerated]
	private void hsLiS4HhsNl(object sender, RoutedEventArgs e)
	{
		foreach (SharedSupportFilterItem support in Supports)
		{
			support.IsSelected = true;
		}
	}

	[CompilerGenerated]
	private void IefiSo6s9DX(object sender, RoutedEventArgs e)
	{
		foreach (SharedSupportFilterItem support in Supports)
		{
			support.IsSelected = false;
		}
	}

	internal static bool npqFyNQHNpNrDOAddF6i()
	{
		return g10b5MQHjlF8SRtwsDrU == null;
	}
}
