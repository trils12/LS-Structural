using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtBeamAuditWindow : BaseWindow, IComponentConnector
{
	private readonly HTAnalysisViewModel k5kNkuxsrvi;

	private bool H6vNk1sKgMh;

	private static object fxnhXs6pfc0XZl4cDbN9;

	public HtBeamAuditWindow(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		k5kNkuxsrvi = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = k5kNkuxsrvi;
	}

	private void i75Nk5DOQrk(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool tTTQBL6pIs6ewomVTUfv()
	{
		return fxnhXs6pfc0XZl4cDbN9 == null;
	}
}
