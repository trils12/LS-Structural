using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public partial class BeamGroupConfigWindow : BaseWindow, IComponentConnector
{
	private bool No3jQgkR39k;

	internal static object jrnvKB6WePXhjfAScBSr;

	public BeamGroupConfigWindow(BeamGroupConfigViewModel beamGroupConfigViewModel_0)
	{
		InitializeComponent();
		DataContext = beamGroupConfigViewModel_0;
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		e.Cancel = true;
		Hide();
	}


	internal static bool f4fpGt6WlAHIKaQUF0cE()
	{
		return jrnvKB6WePXhjfAScBSr == null;
	}
}
