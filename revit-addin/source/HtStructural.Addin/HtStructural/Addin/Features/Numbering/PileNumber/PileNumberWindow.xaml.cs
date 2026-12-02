using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

public partial class PileNumberWindow : BaseWindow, IComponentConnector
{
	private bool qrwUwSCcigD;

	internal static object VUmiSnwvOQdWKG6KM3d4;

	public PileNumberWindow(PileNumberViewModel pileNumberViewModel_0)
	{
		PileNumberWindow bQpPnlHwbNt = this;
		InitializeComponent();
		DataContext = pileNumberViewModel_0;
		if (pileNumberViewModel_0.CloseAction != null)
		{
			return;
		}
		pileNumberViewModel_0.CloseAction = () =>
		{
			try
			{
				bQpPnlHwbNt.DialogResult = pileNumberViewModel_0.DialogResult;
			}
			catch
			{
			}
			bQpPnlHwbNt.Close();
		};
	}


	internal static bool UmhJv5wvqnlKesqH4uqt()
	{
		return VUmiSnwvOQdWKG6KM3d4 == null;
	}
}
