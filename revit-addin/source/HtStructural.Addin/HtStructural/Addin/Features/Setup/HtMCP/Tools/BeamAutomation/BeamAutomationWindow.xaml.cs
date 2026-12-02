using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools.BeamAutomation;

public partial class BeamAutomationWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly BeamAutomationViewModel LBDCixRP7CW;

	private bool riYCimUgEuP;

	private static object DsRClCwauExyr0Ui4xNU;

	public BeamAutomationViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return LBDCixRP7CW;
		}
	}

	public BeamAutomationWindow()
	{
		InitializeComponent();
		LBDCixRP7CW = new BeamAutomationViewModel();
		DataContext = ViewModel;
	}

	private void UmkCiMKfrgn(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void MfbCi9QbLdn(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}


	internal static bool F2bZlFwa1IlKG4SZ4UwP()
	{
		return DsRClCwauExyr0Ui4xNU == null;
	}
}
