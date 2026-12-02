using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.CommandPalette;

public partial class CommandPalettePane : Page, IDockablePaneProvider, INotifyPropertyChanged, IComponentConnector, IStyleConnector
{
	private CommandSearchExecutionHandler u3RLyh8jWVH;

	private ExternalEvent zmaLyw5Ker7;

	private List<CommandPaletteItem> kGHLyQ7dK6Q;

	private bool RMgLy6AmME4;

	private Dictionary<string, List<CommandPaletteItem>> zeeLyr2eZoe;

	private bool NNdLyXDPB9q;

	internal static object LnSl8XwuiMSO5mAdTfj8;

	public Dictionary<string, List<CommandPaletteItem>> FilteredGroups
	{
		get
		{
			return zeeLyr2eZoe;
		}
		set
		{
			zeeLyr2eZoe = value;
			OnPropertyChanged("FilteredGroups");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CommandPalettePane()
	{
		InitializeComponent();
		try
		{
			u3RLyh8jWVH = new CommandSearchExecutionHandler();
			zmaLyw5Ker7 = ExternalEvent.Create(u3RLyh8jWVH);
		}
		catch
		{
		}
		DataContext = this;
		SYjLyRbTw17();
	}

	public void SetupDockablePane(DockablePaneProviderData dockablePaneProviderData_0)
	{
		dockablePaneProviderData_0.FrameworkElement = this;
		dockablePaneProviderData_0.InitialState = new DockablePaneState
		{
			DockPosition = DockPosition.Tabbed,
			TabBehind = DockablePanes.BuiltInDockablePanes.ProjectBrowser
		};
	}

	private void SYjLyRbTw17()
	{
		kGHLyQ7dK6Q = (from c in CommandPaletteRegistry.jwRLym2Pqkg()
			where c.IsEnabled
			select c).ToList();
		object txtSearch = TxtSearch;
		object obj;
		if (txtSearch == null)
		{
			obj = null;
		}
		else
		{
			obj = ((System.Windows.Controls.TextBox)txtSearch).Text;
			if (obj != null)
			{
				goto IL_0050;
			}
		}
		obj = string.Empty;
		goto IL_0050;
		IL_0050:
		RKXLyD79QS8((string)obj);
	}

	public void BTFLyJflf2j()
	{
		SYjLyRbTw17();
	}

	private void RKXLyD79QS8(string string_0)
	{
		if (kGHLyQ7dK6Q == null)
		{
			return;
		}
		IEnumerable<CommandPaletteItem> source = kGHLyQ7dK6Q.AsEnumerable();
		if (RMgLy6AmME4)
		{
			source = source.Where((CommandPaletteItem c) => c.IsPriority);
		}
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			source = source.Where((CommandPaletteItem c) => c.DisplayName.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0 || c.CommandName.IndexOf(string_0, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		Dictionary<string, List<CommandPaletteItem>> filteredGroups = (from c in source
			group c by c.Group).ToDictionary((IGrouping<string, CommandPaletteItem> g) => g.Key, (IGrouping<string, CommandPaletteItem> g) => g.ToList());
		FilteredGroups = filteredGroups;
		IcGroups.ItemsSource = FilteredGroups;
	}

	private void DoLLyb4oK8T(object sender, TextChangedEventArgs e)
	{
		RKXLyD79QS8(((System.Windows.Controls.TextBox)TxtSearch).Text);
	}

	private void cwgLyvQKST0(object sender, RoutedEventArgs e)
	{
		RMgLy6AmME4 = !RMgLy6AmME4;
		((Shape)IconPriority).Fill = (RMgLy6AmME4 ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F9E2AF")) : new SolidColorBrush((Color)ColorConverter.ConvertFromString("#585B70")));
		RKXLyD79QS8(((System.Windows.Controls.TextBox)TxtSearch).Text);
	}

	private void PDcLyBSw1GC(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: CommandPaletteItem dataContext } && dataContext.CommandType != null && u3RLyh8jWVH != null && zmaLyw5Ker7 != null)
		{
			u3RLyh8jWVH.CommandTypeToExecute = dataContext.CommandType;
			zmaLyw5Ker7.Raise();
		}
	}

	private void T6YLyGkrGGZ(object sender, RoutedEventArgs e)
	{
		if (new CommandPaletteConfigWindow().ShowDialog() == true)
		{
			BTFLyJflf2j();
		}
	}

	protected virtual void OnPropertyChanged(string string_0)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_0));
	}

	internal static bool CYpm92wueH1msM2O1Ola()
	{
		return LnSl8XwuiMSO5mAdTfj8 == null;
	}
}
