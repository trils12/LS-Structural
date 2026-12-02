using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public partial class BeamManualRebarWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly BeamManualRebarViewModel kKscNqhTK4f;

	private bool DVwcNghkWqI;

	internal static object keW5mS6tmvaFy4iqZkYE;

	public BeamManualRebarViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return kKscNqhTK4f;
		}
	}

	public BeamManualRebarWindow(HTAnalysisViewModel hTAnalysisViewModel_0, List<HtBeam> list_0)
	{
		InitializeComponent();
		kKscNqhTK4f = new BeamManualRebarViewModel(hTAnalysisViewModel_0, list_0, this);
		DataContext = ViewModel;
	}

	public void FRwcNOCjyA3(List<HtBeam> list_0)
	{
		ViewModel.GQacc6xkSGn(list_0);
	}


	internal static bool JknKtC6tj4Rq8k3qHhlq()
	{
		return keW5mS6tmvaFy4iqZkYE == null;
	}
}
