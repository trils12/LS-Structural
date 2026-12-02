using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public partial class AnalyticalWallLoadWindow : BaseWindow, IComponentConnector
{
	private AnalyticalWallLoadViewModel PxV9bs94fsi;

	private bool FIG9bHRsUQm;

	private static object HaoibKQdCx3ub4Na4rd8;

	public AnalyticalWallLoadWindow(UIApplication uiapplication_0, UIDocument uidocument_0)
	{
		InitializeComponent();
		AnalyticalWallLoadHandler analyticalWallLoadHandler = new AnalyticalWallLoadHandler();
		ExternalEvent externalEvent_ = ExternalEvent.Create(analyticalWallLoadHandler);
		PxV9bs94fsi = new AnalyticalWallLoadViewModel(analyticalWallLoadHandler, externalEvent_, uidocument_0);
		analyticalWallLoadHandler.onx9RIbeUWw(PxV9bs94fsi);
		DataContext = PxV9bs94fsi;
	}

	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
		PxV9bs94fsi?.Dispose();
	}

	private void dwU9bVujZJ3(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void YuV9bnB4k3O(object sender, RoutedEventArgs e)
	{
		if (PxV9bs94fsi == null || !(sender is CheckBox { IsChecked: var isChecked }))
		{
			return;
		}
		bool valueOrDefault = isChecked == true;
		foreach (WallLoadAltWallLoadLevelItem levelItem in PxV9bs94fsi.LevelItems)
		{
			levelItem.IsChecked = valueOrDefault;
		}
	}


	internal static bool W6r5c7QdieBSlAHJjIAo()
	{
		return HaoibKQdCx3ub4Na4rd8 == null;
	}
}
