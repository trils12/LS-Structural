using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Beam.SplitBeam;

public partial class SplitBeamWindow : BaseWindow, IComponentConnector
{
	private SplitBeamViewModel U1ql6CaS4Zs;

	private bool Q4Cl6i6Z0vo;

	private static object ABwvAUQ6bEhCfXxbMNJF;

	public SplitBeamWindow(SplitBeamViewModel splitBeamViewModel_1)
	{
		InitializeComponent();
		U1ql6CaS4Zs = splitBeamViewModel_1;
		DataContext = U1ql6CaS4Zs;
	}

	private void nsil6UlWLG2(object sender, RoutedEventArgs e)
	{
		if (!U1ql6CaS4Zs.HasAnyOptionSelected)
		{
			U1ql6CaS4Zs.StatusMessage = "Vui long chon it nhat 1 tuy chon chia!";
			return;
		}
		U1ql6CaS4Zs.IsConfirmed = true;
		DialogResult = true;
		Close();
	}

	private void qF2l6LRDE4E(object sender, RoutedEventArgs e)
	{
		U1ql6CaS4Zs.IsConfirmed = false;
		DialogResult = false;
		Close();
	}


	internal static bool CBeyEZQ6vBYmdGmp4JsD()
	{
		return ABwvAUQ6bEhCfXxbMNJF == null;
	}
}
