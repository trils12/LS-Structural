using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public partial class CreateEnvelopeWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private bool gwCmFxurLco;

	internal static object oZS4nw6QIHVfRJvt6mfp;

	public CreateEnvelopeWindow(Document document_0, DataSource dataSource_0 = DataSource.Revit, HTAnalysisViewModel hTAnalysisViewModel_0 = null)
	{
		InitializeComponent();
		DataContext = new CreateEnvelopeViewModel(document_0, this, dataSource_0, hTAnalysisViewModel_0);
	}

	private void r8gmF9JAUer(object sender, RoutedEventArgs e)
	{
		if (!(sender is CheckBox { DataContext: EnvelopeSourceComboItem dataContext } checkBox) || !((MultiSelector)ComboDataGrid).SelectedItems.Contains(dataContext))
		{
			return;
		}
		bool valueOrDefault = checkBox.IsChecked == true;
		foreach (object selectedItem in ((MultiSelector)ComboDataGrid).SelectedItems)
		{
			if (selectedItem is EnvelopeSourceComboItem envelopeSourceComboItem2)
			{
				envelopeSourceComboItem2.IsSelected = valueOrDefault;
			}
		}
	}


	internal static bool niQZIC6QywMyjJIgMIfJ()
	{
		return oZS4nw6QIHVfRJvt6mfp == null;
	}
}
