using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtSlabAuditWindow : BaseWindow, IComponentConnector
{
	private readonly HTAnalysisViewModel JoDNFerka0n;

	private bool ztKNFlIceRQ;

	internal static object wphuGH6pkjYNtFodcIyi;

	public HtSlabAuditWindow(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		JoDNFerka0n = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = JoDNFerka0n;
	}

	private void R70NFiIMgvX(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool MTZHIT6pA3LaRkZN526V()
	{
		return wphuGH6pkjYNtFodcIyi == null;
	}
}
