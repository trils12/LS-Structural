using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtSlabRebarConfigWindow : HtDialogShell, IComponentConnector
{
	private readonly SlabRebarConfigViewModel XjpNAOCBO3q;

	private bool TGkNAq8oa2i;

	internal static object z828T66p76i4pjkKMTYR;

	public HtSlabRebarConfigWindow(HtSlabRebarDesignConfig htSlabRebarDesignConfig_0)
	{
		InitializeComponent();
		Applying += OcsNAulFElf;
		XjpNAOCBO3q = new SlabRebarConfigViewModel(htSlabRebarDesignConfig_0 ?? new HtSlabRebarDesignConfig());
		DataContext = XjpNAOCBO3q;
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
				goto IL_0054;
			}
		}
		obj = Application.Current?.MainWindow;
		goto IL_0054;
		IL_0054:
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

	private void OcsNAulFElf(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		XjpNAOCBO3q.D76NAKmnn3p();
	}

	private void zJtNA1kltjR(object sender, RoutedEventArgs e)
	{
		XjpNAOCBO3q.D76NAKmnn3p();
		DialogResult = true;
		Close();
	}

	private void SKXNA7edWR3(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool EEkyGp6pO2BWMsOkZDVU()
	{
		return z828T66p76i4pjkKMTYR == null;
	}
}
