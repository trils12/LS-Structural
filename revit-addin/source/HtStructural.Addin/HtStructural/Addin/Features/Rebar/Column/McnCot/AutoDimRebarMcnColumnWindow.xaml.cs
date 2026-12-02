using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Column.McnCot;

public partial class AutoDimRebarMcnColumnWindow : BaseWindow, IComponentConnector
{
	private bool cnBCQbMTnY3;

	internal static object ia2W49wkGfjTKGjv3Ddv;

	public AutoDimRebarMcnColumnWindow(AutoDimRebarMcnColumnViewModel autoDimRebarMcnColumnViewModel_0)
	{
		InitializeComponent();
		DataContext = autoDimRebarMcnColumnViewModel_0;
		autoDimRebarMcnColumnViewModel_0.CloseAction = Close;
	}


	internal static bool Xu8EcmwkhyZrGt2I1O52()
	{
		return ia2W49wkGfjTKGjv3Ddv == null;
	}
}
