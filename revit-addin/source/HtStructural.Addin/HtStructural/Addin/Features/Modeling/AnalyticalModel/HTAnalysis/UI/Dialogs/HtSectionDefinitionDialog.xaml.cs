using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Dialogs;

public partial class HtSectionDefinitionDialog : HtDialogShell, IComponentConnector
{
	private readonly HTAnalysisViewModel hcycvoi2vFp;

	private static bool YZ3cvk8byTw;

	private bool fLIcvAm9sr6;

	internal static object zCypUC6zB5Nd3xlnjQdv;

	public HtSectionDefinitionDialog(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		InitializeComponent();
		hcycvoi2vFp = hTAnalysisViewModel_1;
		DataContext = hTAnalysisViewModel_1;
		Applying += wSRcvKJS5Yh;
		Closed += (object? sender, EventArgs e) =>
		{
			if (hcycvoi2vFp.IsSectionModalOpen)
			{
				hcycvoi2vFp.IsSectionModalOpen = false;
			}
		};
	}

	private void wSRcvKJS5Yh(object? sender, DialogApplyEventArgs dialogApplyEventArgs_0)
	{
		hcycvoi2vFp.c1mNdwBQZoy();
	}

	public static void zHQcvEfP0Xs(HTAnalysisViewModel hTAnalysisViewModel_1)
	{
		if (YZ3cvk8byTw)
		{
			return;
		}
		YZ3cvk8byTw = true;
		try
		{
			Application current = Application.Current;
			HTAnalysisWindow window_ = ((current != null) ? current.Windows.OfType<HTAnalysisWindow>().FirstOrDefault() : null);
			new HtSectionDefinitionDialog(hTAnalysisViewModel_1).z6kmDwBupQ(window_);
		}
		finally
		{
			YZ3cvk8byTw = false;
			if (hTAnalysisViewModel_1.IsSectionModalOpen)
			{
				hTAnalysisViewModel_1.IsSectionModalOpen = false;
			}
		}
	}


	[CompilerGenerated]
	private void umlcv4MCAZh(object? sender, EventArgs e)
	{
		if (hcycvoi2vFp.IsSectionModalOpen)
		{
			hcycvoi2vFp.IsSectionModalOpen = false;
		}
	}

	internal static bool kM0ogZ6zGiafvnemUvR9()
	{
		return zCypUC6zB5Nd3xlnjQdv == null;
	}
}
