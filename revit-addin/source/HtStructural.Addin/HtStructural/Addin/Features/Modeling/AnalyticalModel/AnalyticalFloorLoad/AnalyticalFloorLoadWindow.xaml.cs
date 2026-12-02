using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalFloorLoad;

public partial class AnalyticalFloorLoadWindow : BaseWindow, IComponentConnector
{
	private AnalyticalFloorLoadHandler HZKjcdCAtCg;

	private ExternalEvent yYPjcpRxA3l;

	private bool DW1jctvepnk;

	private static object pt1hbe62QR36hWbSncoK;

	public AnalyticalFloorLoadWindow(UIApplication uiapplication_0)
	{
		InitializeComponent();
		HZKjcdCAtCg = new AnalyticalFloorLoadHandler();
		yYPjcpRxA3l = ExternalEvent.Create(HZKjcdCAtCg);
		AnalyticalFloorLoadViewModel analyticalFloorLoadViewModel2 = new AnalyticalFloorLoadViewModel(HZKjcdCAtCg, yYPjcpRxA3l, uiapplication_0.ActiveUIDocument);
		HZKjcdCAtCg.X6fjN8o9gqr(analyticalFloorLoadViewModel2);
		DataContext = analyticalFloorLoadViewModel2;
	}

	private void NRwjcFsQFmk(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void EicjcYU5TIl(object sender, DataGridCellEditEndingEventArgs e)
	{
		if (e.EditAction != DataGridEditAction.Commit)
		{
			return;
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			object item = e.Row.Item;
			FloorLoadLayer CnEBjuBedHI = item as FloorLoadLayer;
			if (CnEBjuBedHI != null && e.Column.Header != null && e.Column.Header.ToString() == "Tên vật liệu" && DataContext is AnalyticalFloorLoadViewModel analyticalFloorLoadViewModel2)
			{
				Material material = analyticalFloorLoadViewModel2.MaterialsDatabase.FirstOrDefault((Material m) => m.Name == CnEBjuBedHI.Name);
				if (material != null)
				{
					CnEBjuBedHI.UnitWeight = material.UnitWeight;
					CnEBjuBedHI.LoadFactor = material.LoadFactor;
				}
			}
		}), (DispatcherPriority)4, Array.Empty<object>());
	}

	protected override void OnClosed(EventArgs e)
	{
		if (DataContext is AnalyticalFloorLoadViewModel analyticalFloorLoadViewModel2)
		{
			analyticalFloorLoadViewModel2.Dispose();
		}
		if (yYPjcpRxA3l != null)
		{
			yYPjcpRxA3l = null;
		}
		base.OnClosed(e);
	}


	internal static bool wXdByZ626aWE3C4IBiJL()
	{
		return pt1hbe62QR36hWbSncoK == null;
	}
}
