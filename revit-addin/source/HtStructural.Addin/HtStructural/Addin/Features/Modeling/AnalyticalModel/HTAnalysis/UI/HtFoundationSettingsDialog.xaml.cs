using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtFoundationSettingsDialog : HtDialogShell, IComponentConnector
{
	private readonly HTAnalysisViewModel li8Nopb9mgv;

	private bool qlPNotI5qKT;

	internal static object Iqd2hT6pbjMVdYhTjCTU;

	public HtFoundationSettingsDialog(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		Applying += bWRNoAD56F0;
		li8Nopb9mgv = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = li8Nopb9mgv;
	}

	private void bWRNoAD56F0(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		li8Nopb9mgv.FoundationEngine.mqXNvvcJSpa();
	}

	private void GOqNoF3wnma(object sender, RoutedEventArgs e)
	{
		li8Nopb9mgv.FoundationEngine.mqXNvvcJSpa();
		DialogResult = true;
		Close();
	}

	private void rJwNoYPPZJY(object sender, RoutedEventArgs e)
	{
		li8Nopb9mgv.FoundationEngine.mqXNvvcJSpa();
		DialogResult = true;
		Close();
		li8Nopb9mgv.oblNYcxFtd0();
	}

	private void FWiNodQEOoB(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool bMskPc6pv6dZJ07Io2tW()
	{
		return Iqd2hT6pbjMVdYhTjCTU == null;
	}
}
