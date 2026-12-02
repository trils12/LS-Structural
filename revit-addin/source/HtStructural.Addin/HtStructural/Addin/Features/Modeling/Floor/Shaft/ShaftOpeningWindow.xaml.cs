using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Floor.Shaft;

public partial class ShaftOpeningWindow : BaseWindow, IComponentConnector
{
	private bool Wjk2PmQs7J;

	internal static object OGPMtRh1f29PDyYW3PpB;

	public ShaftOpeningWindow(ShaftOpeningViewModel shaftOpeningViewModel_0)
	{
		InitializeComponent();
		DataContext = shaftOpeningViewModel_0;
		shaftOpeningViewModel_0.RequestClose += () =>
		{
			Close();
		};
	}


	[CompilerGenerated]
	private void t4W2Zd7xiE()
	{
		Close();
	}

	internal static bool XUxT78h1Ie8M7AKrUGAq()
	{
		return OGPMtRh1f29PDyYW3PpB == null;
	}
}
