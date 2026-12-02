using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtsinglefootingAuditWindow : BaseWindow, IComponentConnector
{
	private readonly HTAnalysisViewModel lNmNkyhVUC2;

	private bool vY6NkSrYiyH;

	internal static object IxV7JY6pXdfkLxafbZ7A;

	public HtsinglefootingAuditWindow(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		lNmNkyhVUC2 = hTAnalysisViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = lNmNkyhVUC2;
	}

	private void UktNkIk0c9e(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool FmIKa06p0Nij2bmQwR00()
	{
		return IxV7JY6pXdfkLxafbZ7A == null;
	}
}
