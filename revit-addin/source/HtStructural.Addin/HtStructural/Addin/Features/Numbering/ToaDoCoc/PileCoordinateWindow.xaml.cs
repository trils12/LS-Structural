using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Numbering.ToaDoCoc;

public partial class PileCoordinateWindow : BaseWindow, IComponentConnector
{
	private bool LcoUhEYgDry;

	private static object ute8JQwvvBR67RfFBEiT;

	public PileCoordinateWindow(PileCoordinateViewModel pileCoordinateViewModel_0)
	{
		PileCoordinateWindow CJ3PnCg9kIJ = this;
		InitializeComponent();
		DataContext = pileCoordinateViewModel_0;
		if (pileCoordinateViewModel_0.CloseAction != null)
		{
			return;
		}
		pileCoordinateViewModel_0.CloseAction = () =>
		{
			try
			{
				CJ3PnCg9kIJ.DialogResult = pileCoordinateViewModel_0.DialogResult;
			}
			catch
			{
			}
			CJ3PnCg9kIJ.Close();
		};
	}


	internal static bool xEWsN6wvBVBiMRWrbRIg()
	{
		return ute8JQwvvBR67RfFBEiT == null;
	}
}
