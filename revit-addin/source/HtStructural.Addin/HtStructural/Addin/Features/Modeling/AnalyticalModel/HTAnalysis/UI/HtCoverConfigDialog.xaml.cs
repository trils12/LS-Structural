using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtCoverConfigDialog : HtDialogShell, IComponentConnector
{
	[CompilerGenerated]
	private readonly CoverConfigViewModel O0CN47nLmvh;

	private bool tDVN4O7uJbP;

	private static object qyYGb06px4wD31m46BhI;

	public CoverConfigViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return O0CN47nLmvh;
		}
	}

	public HtCoverConfigDialog(CoverConfig coverConfig_0, string string_0 = "COLUMN_WALL")
	{
		InitializeComponent();
		Applying += lLCN48NoMAa;
		O0CN47nLmvh = new CoverConfigViewModel(coverConfig_0 ?? new CoverConfig(), string_0);
		DataContext = ViewModel;
		Application current = Application.Current;
		object obj;
		if (current == null)
		{
			obj = null;
		}
		else
		{
			obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
			if (obj != null)
			{
				goto IL_0052;
			}
		}
		obj = Application.Current?.MainWindow;
		goto IL_0052;
		IL_0052:
		Window window = (Window)obj;
		if (window != null && window.IsLoaded)
		{
			Owner = window;
		}
		else
		{
			WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
	}

	private void lLCN48NoMAa(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		ViewModel.PhZN4EK7xhX();
	}

	private void jZ9N45E5V06(object sender, RoutedEventArgs e)
	{
		ViewModel.PhZN4EK7xhX();
		DialogResult = true;
		Close();
	}

	private void ws5N4unThxH(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void gH0N41ewtVm(object sender, RoutedEventArgs e)
	{
		ViewModel.j9wN4KMh2v3();
	}


	internal static bool rOmx9u6pmOXdvIq1QBpE()
	{
		return qyYGb06px4wD31m46BhI == null;
	}
}
