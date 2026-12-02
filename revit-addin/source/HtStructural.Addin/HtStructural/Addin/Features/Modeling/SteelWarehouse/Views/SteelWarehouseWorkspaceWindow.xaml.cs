using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Drawing;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelWarehouse;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Views;

public partial class SteelWarehouseWorkspaceWindow : BaseWindow, IComponentConnector
{
	private bool xN6M2xPfA07;

	internal static object igvwjiQuEpab6d4xTrfI;

	private SteelWarehouseWorkspaceViewModel ViewModel => (SteelWarehouseWorkspaceViewModel)DataContext;

	internal SteelWarehouseWorkspaceWindow(SteelWarehouseWorkspaceViewModel steelWarehouseWorkspaceViewModel_0)
	{
		InitializeComponent();
		DataContext = steelWarehouseWorkspaceViewModel_0 ?? throw new ArgumentNullException("viewModel");
	}

	private void PreviewHost_MemberSelected(object? sender, MemberSelectedEventArgs e)
	{
		ViewModel.cHLM2PZyb3s(e.MemberId);
	}

	private void KYVM29NGSUh(object sender, RoutedEventArgs e)
	{
		PreviewHost.T4uMOUwHmyZ();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		if ((int)e.Key != 49)
		{
			if ((int)e.Key == 35 || (int)e.Key == 75)
			{
				ViewModel.ViewMode = PreviewViewMode.Elevation2D;
				e.Handled = true;
			}
			else if ((int)e.Key == 36 || (int)e.Key == 76)
			{
				ViewModel.ViewMode = PreviewViewMode.FrameArray3D;
				e.Handled = true;
			}
		}
		else
		{
			PreviewHost.T4uMOUwHmyZ();
			e.Handled = true;
		}
	}


	internal static bool MB73WEQu4CL5XDHsVkaa()
	{
		return igvwjiQuEpab6d4xTrfI == null;
	}
}
