using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public partial class SplitByLevelWindow : BaseWindow, IComponentConnector
{
	private readonly SplitByLevelViewModel bYmlB2MFpeG;

	private readonly SplitByLevelViewModel onalBfG3qVN;

	private readonly ExternalEvent VatlBIcL90b;

	private readonly ExternalEvent WGilByF48Wl;

	private bool kTrlBSjf07N;

	internal static object YxMs1aQwuniRQ7ttNhsZ;

	public SplitByLevelWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		SplitByLevelHandler splitByLevelHandler = new SplitByLevelHandler("SplitColumnByLevelHandler");
		VatlBIcL90b = ExternalEvent.Create(splitByLevelHandler);
		bYmlB2MFpeG = aTulBXo9slj(uiapplication_0, new ColumnSplitStrategy(), splitByLevelHandler, VatlBIcL90b);
		SplitByLevelHandler splitByLevelHandler2 = new SplitByLevelHandler("SplitWallByLevelHandler");
		WGilByF48Wl = ExternalEvent.Create(splitByLevelHandler2);
		onalBfG3qVN = aTulBXo9slj(uiapplication_0, new WallSplitStrategy(), splitByLevelHandler2, WGilByF48Wl);
		((ItemsControl)MainTabs).ItemsSource = new SplitByLevelViewModel[2] { bYmlB2MFpeG, onalBfG3qVN };
	}

	private SplitByLevelViewModel aTulBXo9slj(UIApplication uiapplication_0, ISplitByLevelStrategy iSplitByLevelStrategy_0, SplitByLevelHandler splitByLevelHandler_0, ExternalEvent externalEvent_2)
	{
		return new SplitByLevelViewModel(uiapplication_0, iSplitByLevelStrategy_0, splitByLevelHandler_0, externalEvent_2)
		{
			HideWindow = Hide,
			ShowWindow = () =>
			{
				Show();
				Activate();
			},
			CloseWindow = Close
		};
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		if (bYmlB2MFpeG.IsRunning || onalBfG3qVN.IsRunning)
		{
			e.Cancel = true;
		}
		else
		{
			base.OnClosing(e);
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		try
		{
			VatlBIcL90b?.Dispose();
		}
		catch
		{
		}
		try
		{
			WGilByF48Wl?.Dispose();
		}
		catch
		{
		}
		base.OnClosed(e);
	}


	[CompilerGenerated]
	private void zIslB08BmTT()
	{
		Show();
		Activate();
	}

	internal static bool QDMkTkQw1IbB9R6uFb0K()
	{
		return YxMs1aQwuniRQ7ttNhsZ == null;
	}
}
