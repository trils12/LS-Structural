using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class HtMemberDiagramDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly HtMemberDiagramViewModel Ph8cTATPWPE;

	private bool MWRcTFctDiv;

	internal static object kvshub6thAlMqAkxWrPd;

	public HtMemberDiagramViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return Ph8cTATPWPE;
		}
	}

	public HtMemberDiagramDialog(HtMemberDiagramViewModel htMemberDiagramViewModel_1)
	{
		InitializeComponent();
		Ph8cTATPWPE = htMemberDiagramViewModel_1;
		DataContext = htMemberDiagramViewModel_1;
	}

	private void cWAcTkxki93(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool j8aFP46twIUhfmFiFgIt()
	{
		return kvshub6thAlMqAkxWrPd == null;
	}
}
