using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Cost;

public partial class RoughStructureEstimationWindow : BaseWindow, IComponentConnector
{
	private readonly RoughStructureEstimationViewModel crYFumXrL2;

	private bool AiOF1idjYM;

	internal static object nNpOJThgm1k7cMRuQYFT;

	public RoughStructureEstimationWindow(UIApplication uiapplication_0, RoughStructureEstimationHandler roughStructureEstimationHandler_0, ExternalEvent externalEvent_0)
	{
		InitializeComponent();
		crYFumXrL2 = new RoughStructureEstimationViewModel(uiapplication_0, roughStructureEstimationHandler_0, externalEvent_0);
		DataContext = crYFumXrL2;
	}

	private void OcvFW9A9QL(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (crYFumXrL2 != null)
		{
			crYFumXrL2.SelectedWbsNode = e.NewValue as WbsNode;
		}
	}

	private void JSdF8bUlQb(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.MenuItem { Tag: string tag } menuItem))
		{
			return;
		}
		System.Windows.Controls.ContextMenu contextMenu = null;
		for (DependencyObject val = (DependencyObject)(object)menuItem; val != null; val = LogicalTreeHelper.GetParent(val) ?? VisualTreeHelper.GetParent(val))
		{
			if (val is System.Windows.Controls.ContextMenu contextMenu2)
			{
				contextMenu = contextMenu2;
				break;
			}
		}
		if (contextMenu == null)
		{
			return;
		}
		DataGrid dataGrid = null;
		if (contextMenu.PlacementTarget is DataGrid dataGrid2)
		{
			dataGrid = dataGrid2;
		}
		else if (contextMenu.PlacementTarget != null)
		{
			for (DependencyObject val2 = (DependencyObject)(object)contextMenu.PlacementTarget; val2 != null; val2 = VisualTreeHelper.GetParent(val2))
			{
				if (val2 is DataGrid dataGrid3)
				{
					dataGrid = dataGrid3;
					break;
				}
			}
		}
		if (dataGrid != null)
		{
			List<CostEstimationElement> list = dataGrid.SelectedItems.Cast<CostEstimationElement>().ToList();
			if (list.Count != 0 && crYFumXrL2 != null)
			{
				crYFumXrL2.hmtULtYtmWZ(list, tag);
			}
		}
	}

	private void wP1F5jCWGP(object sender, MouseButtonEventArgs e)
	{
		if (sender is DataGrid { SelectedItem: CostEstimationElement selectedItem } && crYFumXrL2 != null)
		{
			crYFumXrL2.aMVUCPyMXaq(selectedItem.ElementId);
		}
	}


	internal static bool CSIOyJhgj3bAFahCs6n8()
	{
		return nNpOJThgm1k7cMRuQYFT == null;
	}
}
