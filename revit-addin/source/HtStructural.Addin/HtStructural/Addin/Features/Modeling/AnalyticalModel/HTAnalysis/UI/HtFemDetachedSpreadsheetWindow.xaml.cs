using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtFemDetachedSpreadsheetWindow : BaseWindow, IComponentConnector
{
	private readonly HTAnalysisViewModel hEkNkXKuw9J;

	private bool Tw9Nk0q6Kmv;

	internal static object eNGebg6pQ8chr3gbClH5;

	public HtFemDetachedSpreadsheetWindow(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		hEkNkXKuw9J = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = hEkNkXKuw9J;
		Closed += ODeNk639UOv;
	}

	private void ODeNk639UOv(object? sender, EventArgs e)
	{
		hEkNkXKuw9J.IsSpreadsheetDetached = false;
	}

	private void aJ6NkrS8VM9(object sender, RoutedEventArgs e)
	{
		hEkNkXKuw9J.IsSpreadsheetDetached = false;
		Close();
	}


	internal static bool jrrA0o6p6EmV0Lyy087U()
	{
		return eNGebg6pQ8chr3gbClH5 == null;
	}
}
