using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtRebarSpecConfigDialog : HtDialogShell, IComponentConnector
{
	[CompilerGenerated]
	private readonly RebarSpecConfigViewModel qMtNoNUCWQD;

	private bool dhjNocQZnkj;

	private static object xQQXed6p3nKlsItZxeu9;

	public RebarSpecConfigViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return qMtNoNUCWQD;
		}
	}

	public HtRebarSpecConfigDialog(RebarSpecConfig rebarSpecConfig_0, string string_0 = "COLUMN_WALL")
	{
		InitializeComponent();
		Applying += NLyNo92Ku1y;
		qMtNoNUCWQD = new RebarSpecConfigViewModel(rebarSpecConfig_0 ?? new RebarSpecConfig(), string_0);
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
		if (window == null || !window.IsLoaded)
		{
			WindowStartupLocation = WindowStartupLocation.CenterScreen;
		}
		else
		{
			Owner = window;
		}
	}

	private void NLyNo92Ku1y(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		ViewModel.gkPNoJUSKCH();
	}

	private void q6qNoxLIw1Y(object sender, RoutedEventArgs e)
	{
		ViewModel.gkPNoJUSKCH();
		DialogResult = true;
		Close();
	}

	private void zHkNomHLFGs(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void kNeNojvU7D4(object sender, RoutedEventArgs e)
	{
		ViewModel.z6kNoR730VP();
	}


	internal static bool bVDDvf6pZZmaXymR4bL5()
	{
		return xQQXed6p3nKlsItZxeu9 == null;
	}
}
