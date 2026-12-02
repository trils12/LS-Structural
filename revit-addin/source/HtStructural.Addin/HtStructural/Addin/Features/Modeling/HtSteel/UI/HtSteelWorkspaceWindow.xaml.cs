using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

namespace HtStructural.Addin.Features.Modeling.HtSteel.UI;

public partial class HtSteelWorkspaceWindow : BaseWindow, IComponentConnector
{
	private readonly HtSteelWorkspaceController dFPMJCopb4d;

	private bool c6IMJiMiZyO;

	private static object opRryYQWttM9JNJrQmTc;

	protected override bool UseNonLayeredCustomChrome => true;

	public HtSteelWorkspaceWindow(HtSteelWorkspaceViewModel htSteelWorkspaceViewModel_0)
	{
		InitializeComponent();
		DataContext = htSteelWorkspaceViewModel_0;
		dFPMJCopb4d = new HtSteelWorkspaceController(this, Viewport, DrawingPreviewCanvas, htSteelWorkspaceViewModel_0);
		Closed += (object? sender, EventArgs e) =>
		{
			dFPMJCopb4d.boTMPFCJdkV();
		};
	}


	[CompilerGenerated]
	private void vlYMJLS2eQG(object? sender, EventArgs e)
	{
		dFPMJCopb4d.boTMPFCJdkV();
	}

	internal static bool wCteYkQWzX7hUgEhbWws()
	{
		return opRryYQWttM9JNJrQmTc == null;
	}
}
