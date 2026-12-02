using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools.SlabAutomation;

public partial class SlabAutomationWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly SlabAutomationViewModel HGmCCPMSyho;

	private bool lEPCCRUKp8J;

	internal static object ptfUAPwa6QJVavUBoaHr;

	public SlabAutomationViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return HGmCCPMSyho;
		}
	}

	public SlabAutomationWindow()
	{
		InitializeComponent();
		HGmCCPMSyho = new SlabAutomationViewModel();
		DataContext = ViewModel;
	}

	private void FsvCC3hjqAu(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void aQUCCZf7U2i(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}


	internal static bool YVAIDPwarbG4NcXHDGlP()
	{
		return ptfUAPwa6QJVavUBoaHr == null;
	}
}
