using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI.Controls;

public partial class HtFemSpreadsheetDrawer : UserControl, IComponentConnector
{
	private bool Yhicbd6vtO8;

	private static object tZHxNg6zsPrRvhfn5IOL;

	public HtFemSpreadsheetDrawer()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		DataContextChanged += MRDcb4ZYiOR;
	}

	private void MRDcb4ZYiOR(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is HTAnalysisViewModel hTAnalysisViewModel)
		{
			hTAnalysisViewModel.RequestScrollRebarItem = null;
		}
		if (e.NewValue is HTAnalysisViewModel hTAnalysisViewModel2)
		{
			hTAnalysisViewModel2.RequestScrollRebarItem = BPCcboeqwwP;
		}
	}

	private void BPCcboeqwwP(object object_1)
	{
		((DispatcherObject)this).Dispatcher.InvokeAsync((Action)(() =>
		{
			if (object_1 != null)
			{
				HTAnalysisViewModel hTAnalysisViewModel = DataContext as HTAnalysisViewModel;
				if (BeamChainMappingDataGrid != null && ((UIElement)BeamChainMappingDataGrid).IsVisible && hTAnalysisViewModel?.SelectedBeamChainMappingGroup != null)
				{
					((Selector)BeamChainMappingDataGrid).SelectedItem = hTAnalysisViewModel.SelectedBeamChainMappingGroup;
					((DataGrid)BeamChainMappingDataGrid).ScrollIntoView((object)hTAnalysisViewModel.SelectedBeamChainMappingGroup);
				}
				if (BeamSpanMappingDataGrid == null || !((UIElement)BeamSpanMappingDataGrid).IsVisible)
				{
					if (BeamRebarDataGrid == null || !((UIElement)BeamRebarDataGrid).IsVisible)
					{
						if (ColumnRebarDataGrid != null && ((UIElement)ColumnRebarDataGrid).IsVisible)
						{
							((Selector)ColumnRebarDataGrid).SelectedItem = object_1;
							((DataGrid)ColumnRebarDataGrid).ScrollIntoView(object_1);
						}
						else if (SlabRebarDataGrid != null && ((UIElement)SlabRebarDataGrid).IsVisible)
						{
							((Selector)SlabRebarDataGrid).SelectedItem = object_1;
							((DataGrid)SlabRebarDataGrid).ScrollIntoView(object_1);
						}
					}
					else
					{
						((Selector)BeamRebarDataGrid).SelectedItem = object_1;
						((DataGrid)BeamRebarDataGrid).ScrollIntoView(object_1);
					}
				}
				else
				{
					((Selector)BeamSpanMappingDataGrid).SelectedItem = object_1;
					((DataGrid)BeamSpanMappingDataGrid).ScrollIntoView(object_1);
				}
			}
		}));
	}

	private void qegcbknEKf4(object sender, MouseButtonEventArgs e)
	{
		if (DataContext is HTAnalysisViewModel { SelectedFinderItem: not null, SelectFinderCommand: { } selectFinderCommand })
		{
			selectFinderCommand.Execute(null);
		}
	}

	private void ALIcbAHCBkl(object sender, MouseButtonEventArgs e)
	{
		if (DataContext is HTAnalysisViewModel hTAnalysisViewModel)
		{
			hTAnalysisViewModel.JfVNdjcGoVL();
		}
	}

	private void AiUcbFQAdWk(object sender, MouseButtonEventArgs e)
	{
		if (DataContext is HTAnalysisViewModel hTAnalysisViewModel)
		{
			hTAnalysisViewModel.bGeNdcEGg2s();
		}
	}

	private void s8ecbY4yeSL(object sender, MouseButtonEventArgs e)
	{
		if (DataContext is HTAnalysisViewModel hTAnalysisViewModel)
		{
			hTAnalysisViewModel.pbnNd3CEjmU();
		}
	}

	internal static bool F5VvNF6zHkiFv34CMFwM()
	{
		return tZHxNg6zsPrRvhfn5IOL == null;
	}
}
