using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtDesignCombosDialog : HtDialogShell, IComponentConnector
{
	private readonly HTAnalysisViewModel Xc7NASPIFbR;

	private bool CXcNAWOuOj5;

	internal static object ipGls16p5kY8qsCRqyh0;

	public HtDesignCombosDialog(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		Applying += G7bNAffJPLP;
		Xc7NASPIFbR = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = Xc7NASPIFbR;
		Application current = Application.Current;
		object obj;
		if (current != null)
		{
			obj = current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault();
			if (obj != null)
			{
				goto IL_0059;
			}
		}
		else
		{
			obj = null;
		}
		obj = Application.Current?.MainWindow;
		goto IL_0059;
		IL_0059:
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

	private void G7bNAffJPLP(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
	}

	private void P7WNAI6Kk9A(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void ec8NAyfC8a0(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool PXLwBq6puyMB80OCTRTC()
	{
		return ipGls16p5kY8qsCRqyh0 == null;
	}
}
