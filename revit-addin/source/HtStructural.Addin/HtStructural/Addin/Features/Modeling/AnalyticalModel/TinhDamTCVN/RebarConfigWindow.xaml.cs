using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public partial class RebarConfigWindow : BaseWindow, IComponentConnector
{
	private bool xicjSPIF8qC;

	private static object vPPZMJ650mTN07InKWar;

	public RebarConfigWindow()
		: this(null)
	{
	}

	public RebarConfigWindow(IEnumerable<double> ienumerable_0)
	{
		InitializeComponent();
		((BeamRebarConfigViewModel)(DataContext = new BeamRebarConfigViewModel(ienumerable_0))).CloseAction = () =>
		{
			Close();
		};
	}


	[CompilerGenerated]
	private void x3ojSZlWTpn()
	{
		Close();
	}

	internal static bool jiEY7S652ZEHOVmWmArL()
	{
		return vPPZMJ650mTN07InKWar == null;
	}
}
